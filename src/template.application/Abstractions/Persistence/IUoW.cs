namespace template.application.Abstractions.Persistence;

public interface IUoW : IAsyncDisposable, IDbSession
{
    // register IRepositories here, e.g.
    //    IAppraisalCodeWriteRepo AppraisalCode { get; }

}
