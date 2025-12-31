using LongRunningTasks.Application;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Volo.Abp;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using Volo.Abp.Swashbuckle;

namespace LongRunningTasks.API;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpSwashbuckleModule),
    typeof(LongRunningTasksApplicationModule)
    )]
public class LongRunningTasksAPIModule : AbpModule
{
    public override Task ConfigureServicesAsync(ServiceConfigurationContext context)
    {
        context.Services.AddAbpSwaggerGen(
            options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "3.14", Version = "v1" });
                options.DocInclusionPredicate((docName, description) => true);
                options.CustomSchemaIds(type => type.FullName);
                options.DocumentFilter<CustomSwaggerFilter>();
            });


        return base.ConfigureServicesAsync(context);
    }

    public override Task OnApplicationInitializationAsync(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseAbpRequestLocalization();

        app.UseCorrelationId();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseCors();

        app.UseUnitOfWork();
        app.UseAuthorization();

        //app.UseHangfireDashboard("/worker-manager-xy2", new DashboardOptions
        //{
        //    IgnoreAntiforgeryToken = true
        //});
        app.UseSwagger();
        app.UseAbpSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "3.14 API");
        });
        app.UseAuditing();
        app.UseConfiguredEndpoints();

        return base.OnApplicationInitializationAsync(context);
    }
}

file class CustomSwaggerFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        swaggerDoc.Paths
            .Where(x => x.Key.StartsWith("/api/abp", StringComparison.InvariantCultureIgnoreCase))
            .ToList()
            .ForEach(x => swaggerDoc.Paths.Remove(x.Key));

        IDictionary<string, OpenApiSchema> _remove = swaggerDoc.Components.Schemas;
        foreach (KeyValuePair<string, OpenApiSchema> _item in _remove.Where(kv => kv.Key.Contains("abp", StringComparison.InvariantCultureIgnoreCase)))
        {
            swaggerDoc.Components.Schemas.Remove(_item.Key);
        }
    }
}