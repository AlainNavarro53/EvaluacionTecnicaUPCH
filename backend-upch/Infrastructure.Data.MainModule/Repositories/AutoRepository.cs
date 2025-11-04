using Domain.MainModule.Entities;
using Domain.MainModule.Repositories;
using Infrastructure.Data.MainModule.Context;

namespace Infrastructure.Data.MainModule.Repositories;

public sealed class AutoRepository(DataContext context) : BaseRepository<Auto>(context), IAutoRepository;

