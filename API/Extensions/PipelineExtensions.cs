namespace API.Extensions;

public static class PipelineExtensions
{
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseRequestLogging();
        app.UseExceptionHandler();
        app.UseOpenApiDocumentation();
        app.UseStatusCodePagesWithReExecute("/errors/{0}");
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseCors(CorsPolicies.AllowAll);
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapRealTime();
        app.MapHealthChecks("/health");
        app.MapControllers();

        return app;
    }
}
