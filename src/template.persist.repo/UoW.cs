using template.application.Abstractions.Persistence;
using template.persist.repo.Common;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace template.persist.repo;

public class UoW : BaseUoW<UoW>, IUoW
{
    // --------------------------------------------------------------------
    // Factories
    // --------------------------------------------------------------------

    //private readonly Func<IAPWriteUoW, IAppraisalCodeWriteRepo> _appraisalCodeFactory;


    // --------------------------------------------------------------------
    // CTOR, inject factories as needed
    // --------------------------------------------------------------------
    public UoW(
    NpgsqlDataSource dataSource,
    ILogger<UoW> log
    //Func<IAPWriteUoW, IAppraisalCodeWriteRepo> appraisalCodeFactory
        )
        : base(dataSource, log)
    {
        // _appraisalCodeFactory = appraisalCodeFactory;
    }


    // --------------------------------------------------------------------
    // Repositories
    // --------------------------------------------------------------------

    //public IAppraisalCodeWriteRepo AppraisalCode
    //=> GetRepo(ref _appraisalCode, _appraisalCodeFactory, this);

}
