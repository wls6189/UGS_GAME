using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Unity.Services.CloudCode.Apis;
using Unity.Services.CloudCode.Core;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.InteropServices;
using CloudCodeReference;
using System.ComponentModel.DataAnnotations;
namespace HelloWorld;

public class MyModule
{
    ILogger<MyModule> logger; // 로그 찍는데 사용

    public MyModule(ILogger<MyModule> logger)
    {
        this.logger = logger;
    }

    // Hello 함수를 서버에서 부를 때는 SayHello 함수로 불러주세요
    [CloudCodeFunction("SayHello")]
    public string Hello(string name)
    {
        return $"Hello, {name}!";
    }

    //[CloudCodeFunction("GetGacha")]
    //public async Task<string> GetGacha(IExecutionContext context, IGameApiClient apiClient)
    //{
    //    //IGameApiClient apiClient; // UGS 기능들을 쓰는 데 사용
    //    var result = await apiClient.CloudSaveData.GetItemsAsync(context, context.AccessToken, context.ProjectId, context.PlayerId,
    //        new List<string> { "Player" });

    //    string savedData = result.Data.Results.First().Value.ToString();

    //    logger.LogDebug(savedData);

    //    return savedData;
    //}

    //플레이어 레벨과 경험치 구현 관련 메서드
    [CloudCodeFunction("GetGacha")]
    public async Task<string> GetGacha(IExecutionContext context, IGameApiClient apiClient)
    {
        //IGameApiClient apiClient; // UGS 기능들을 쓰는 데 사용
        //var result = await apiClient.CloudSaveData.GetItemsAsync(context, context.AccessToken, context.ProjectId, context.PlayerId,
        //    new List<string> { "Player" });

        //string savedData = result.Data.Results.First().Value.ToString();

        //logger.LogDebug(savedData);

        GachaManager gachaManager = new GachaManager(logger, apiClient);
        string result = await gachaManager.DoGacha(context);

        return result;
    }


    public class ModuleConfig : ICloudCodeSetup
    {
        // apiClient를 사용하려면 이 클래스를 작성해주어야 합니다.
        public void Setup(ICloudCodeConfig config)
        {
            config.Dependencies.AddSingleton(GameApiClient.Create());
        }

    }
}


