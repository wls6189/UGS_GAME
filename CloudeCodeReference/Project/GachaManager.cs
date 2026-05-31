using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Services.CloudCode.Apis;
using Unity.Services.CloudCode.Core;

namespace Project
{
    internal class GachaManager
    {
        ILogger<MyModule> logger;
        IGameApiClient apiClient;

        internal class GachaItem
        {
            public string Name { get; set; }
            public int Factor { get; set; }
        }

        public GachaManager(ILogger<MyModule> logger, IGameApiClient apiClient)
        {
            this.logger = logger;
            this.apiClient = apiClient;
        }

        public async Task<string> DoGaCha(IExecutionContext context)
        {
            var result = apiClient.RemoteConfigSettings.AssignSettingsGetAsync(
                context,
                context.AccessToken,
                context.ProjectId,
                context.EnvironmentId,
                null,
                new List<string> { "GachaProbabilityTable" }
                );

            List<GachaItem> items = JsonConvert.DeserializeObject<List<GachaItem>>(
                result.Result.Data.Configs.Settings["GachaProbabilityTable"].ToString());

            foreach (GachaItem item in items)
            {
                logger.LogDebug(item.Name + " " + item.Factor);
            }

            return " ";

            //int totalFactor = items.Sum(item => item.Factor);

            //string selectedName = "";
            //Random random = new Random();
            //int randomValue = random.Next(totalFactor);
            //int countWeight = 0;

            //foreach (GachaItem item in items)
            //{
            //    countWeight += item.Factor;
            //    if (randomValue < countWeight)
            //    {
            //        selectedName = item.Name;
            //        break;
            //    }
            //}

            //return selectedName;

            //return JsonConvert.SerializeObject(items);
        }
    }
}