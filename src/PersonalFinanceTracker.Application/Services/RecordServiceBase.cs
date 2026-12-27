using PersonalFinanceTracker.Application.Common;
using PersonalFinanceTracker.Application.DTOs;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Domain.Interfaces;
using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Application.Services;

/// <summary>
/// CRUD use-cases shared by Income, Expense and Expected Expense. Subclasses only say how to create/edit
/// their entity. Editing never changes a record's period (the entity does not allow it).
/// </summary>
public abstract class RecordServiceBase<TRecord> : IRecordService where TRecord : FinancialRecord
{
    protected readonly IPeriodRecordRepository<TRecord> _repository;
    protected readonly IClock _clock;
    protected readonly IDataChangeNotifier _notifier;

    protected RecordServiceBase(IPeriodRecordRepository<TRecord> repository, IClock clock, IDataChangeNotifier notifier)
    {
        _repository = repository;
        _clock = clock;
        _notifier = notifier;
    }

    protected abstract string LabelName { get; }
    protected abstract string LabelOf(TRecord record);
    protected abstract TRecord Create(string label, decimal amount, Period period, DateTimeOffset now);
    protected abstract void Apply(TRecord record, string label, decimal amount, DateTimeOffset now);

    public async Task<Result<IReadOnlyList<RecordDto>>> GetByPeriodAsync(Period period, CancellationToken ct = default)
    {
        try
        {
            var records = await _repository.GetByPeriodAsync(period, ct);
            IReadOnlyList<RecordDto> dtos = records.OrderBy(r => r.CreatedAt).Select(ToDto).ToList();
            return Result.Success(dtos);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure<IReadOnlyList<RecordDto>>(ErrorMapper.From(ex));
        }
    }

    public async Task<Result<RecordDto>> AddAsync(SaveRecordRequest request, CancellationToken ct = default)
    {
        var validation = RecordValidator.Validate(LabelName, request.Label, request.Amount);
        if (validation.IsFailure) return Result.Failure<RecordDto>(validation.Error);

        try
        {
            var record = Create(request.Label.Trim(), request.Amount, request.Period, _clock.UtcNow);
            await _repository.AddAsync(record, ct);
            _notifier.NotifyChanged();
            return Result.Success(ToDto(record));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure<RecordDto>(ErrorMapper.From(ex));
        }
    }

    public async Task<Result<RecordDto>> UpdateAsync(string id, SaveRecordRequest request, CancellationToken ct = default)
    {
        var validation = RecordValidator.Validate(LabelName, request.Label, request.Amount);
        if (validation.IsFailure) return Result.Failure<RecordDto>(validation.Error);

        try
        {
            var record = await _repository.GetByIdAsync(id, ct);
            if (record is null)
                return Result.Failure<RecordDto>(Error.NotFound("This record no longer exists. It may have been deleted."));

            Apply(record, request.Label.Trim(), request.Amount, _clock.UtcNow); // period is untouched
            await _repository.UpdateAsync(record, ct);
            _notifier.NotifyChanged();
            return Result.Success(ToDto(record));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure<RecordDto>(ErrorMapper.From(ex));
        }
    }

    public async Task<Result> DeleteAsync(string id, CancellationToken ct = default)
    {
        try
        {
            await _repository.DeleteAsync(id, ct);
            _notifier.NotifyChanged();
            return Result.Success();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure(ErrorMapper.From(ex));
        }
    }

    private RecordDto ToDto(TRecord r) => new(r.Id, LabelOf(r), r.Amount, r.Period);
}