using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Interfaces;

namespace ExpenseTracker.Application.Services;

public interface IExpenseService
{
    Task<IEnumerable<Expense>> GetAllAsync();
    Task<Expense?> GetByIdAsync(Guid id);
    Task<Expense> CreateAsync(string description, decimal amount, DateTime date, string category);
    Task<Expense?> UpdateAsync(Guid id, string description, decimal amount, DateTime date, string category);
    Task<bool> DeleteAsync(Guid id);
}

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ExpenseService(IExpenseRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Expense>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Expense?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Expense> CreateAsync(string description, decimal amount, DateTime date, string category)
    {
        var expense = new Expense(description, amount, date, category);
        await _repository.AddAsync(expense);
        await _unitOfWork.SaveChangesAsync();
        return expense;
    }

    public async Task<Expense?> UpdateAsync(Guid id, string description, decimal amount, DateTime date, string category)
    {
        var expense = await _repository.GetByIdAsync(id);
        if (expense == null) return null;

        expense.Update(description, amount, date, category);
        await _repository.UpdateAsync(expense);
        await _unitOfWork.SaveChangesAsync();
        return expense;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var expense = await _repository.GetByIdAsync(id);
        if (expense == null) return false;

        await _repository.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}