
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Project;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Services.CloudCode.Apis;
using Unity.Services.CloudCode.Core;
using Unity.Services.CloudCode.Shared;
using Unity.Services.CloudSave;

public class MyModule
{
    ILogger<MyModule> logger;   // 로그 찍는데 쓸거임
    IGameApiClient apiClient;

    public MyModule(ILogger<MyModule> logger)
    {
        this.logger = logger;
    }

    [CloudCodeFunction("SayHello")]
    public string Hello(string name)
    {
        return $"Hello, {name}!";
    }

    [CloudCodeFunction("GetGacha")]
    public async Task<string> GetCacha(IExecutionContext context, IGameApiClient gameApiClient)
    {
        var result = await gameApiClient.CloudSaveData.GetItemsAsync(context, context.AccessToken, context.ProjectId, context.PlayerId,
            new List<string> { "Player" });

        string savedData = result.Data.Results.First().Value.ToString();
        logger.LogDebug(savedData);

        return savedData;

        //GachaManager gachaManager = new GachaManager(logger, apiClient);
        //string result = await gachaManager.DoGaCha(context);
        //return result;
    }

    public class ModuleConfig : ICloudCodeSetup
    {
        public void Setup(ICloudCodeConfig config)
        {
            config.Dependencies.AddSingleton(GameApiClient.Create());
        }
    }
}