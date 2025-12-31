using LongRunningTasks.API;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.AddAppSettingsSecretsJson()
        .UseAutofac();

    await builder.AddApplicationAsync<LongRunningTasksAPIModule>();

    var app = builder.Build();
    await app.InitializeApplicationAsync();
    await app.RunAsync();
    return 0;
}
catch (Exception)
{
    return 1;
}