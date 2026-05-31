using HelloWorld;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Services.CloudCode.Apis;
using Unity.Services.CloudCode.Core;

namespace CloudCodeReference
{
    internal class GachaManager
    {
        // CloudCodeReference 경로에 class를 추가하면
        // 서버의 가챠 데이터와 유니티의 UGSManager 코드를 불러올 수 있다.
        // 이 파일은 Example.cs에서 불러와 사용할 예정
        ILogger<MyModule> logger;
        IGameApiClient apiClient;

        [Serializable]
        internal class GachaItem
        {
            // 서버에 저장된 JSON 데이터를 불러온다.
            public string Name { get; set; }
            public float Factor { get; set; }
        }


        public GachaManager(ILogger<MyModule> logger, IGameApiClient apiClient)
        {
            this.logger = logger;
            this.apiClient = apiClient;
        }

        public async Task<string> DoGacha(IExecutionContext context)
        {
            var result = await apiClient.RemoteConfigSettings.AssignSettingsGetAsync(
                context,
                context.AccessToken,
                context.ProjectId,
                context.EnvironmentId,
                null,
                new List<string> { "GachaProbabilityTable" });

            List<GachaItem> items =
                JsonConvert.DeserializeObject<List<GachaItem>>(
                    result.Data.Configs.Settings["GachaProbabilityTable"].ToString());

            foreach (GachaItem item in items)
            {
                logger.LogDebug(item.Name + " " + item.Factor);

            }

            return "";
        }
    }
}


