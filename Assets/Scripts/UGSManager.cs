using System;
using TMPro;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Economy;
using System.Linq;
using Unity.Services.Economy.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
using UnityEngine.SocialPlatforms.Impl;
using Unity.Services.Leaderboards;
using Newtonsoft.Json;
using Unity.Services.CloudCode;
using Unity.Services.CloudCode.GeneratedBindings;
using UnityEngine.UI;

public class UGSManager : MonoBehaviour
{
    [SerializeField]
    Text userIdTmp;
    [SerializeField]
    Text ssalInfo;
    [SerializeField]
    Text gachatTicketInfo;
    [SerializeField]
    Text playerDataTmp;

    List<PlayersInventoryItem> items = new List<PlayersInventoryItem>();


    LevelData levelData;

    async void Start()
    {
        // 유니티 서비스를 이용하기 전 초기화
        await UnityServices.InitializeAsync();
        // 게스트 로그인 구현, 이 기기로 로그인 하면 같은 계정으로 인식
        await AuthenticationService.Instance.SignInAnonymouslyAsync();

        if (AuthenticationService.Instance.IsSignedIn)
        {
            // 로그인 성공시
            userIdTmp.text = "Player ID : " + AuthenticationService.Instance.PlayerId;

            // Player Name 변경
            await AuthenticationService.Instance.UpdatePlayerNameAsync("Nell");


            CallCloudFunction();
        }
        else
        {
            // 로그인 실패시 초기 화면으로 돌아간다.
            Debug.Log("");
        }
    }

    async void CallCloudFunction()
    {
        // 서버에서 함수 호출
        try
        {
            //var module = new CloudCodeReferenceBindings(CloudCodeService.Instance);
            //var result = await module.SayHello(" World");

            var module = new CloudCodeReferenceBindings(CloudCodeService.Instance);
            var result = await module.GetGacha();

            Debug.Log("cloud code result : " + result);
        }
        catch (CloudCodeException e)
        {
            Debug.Log(e.Message);
        }
    }

    async void GetCurrency()
    {
        GetBalancesResult result = await EconomyService.Instance.PlayerBalances.GetBalancesAsync();

        foreach (var balance in result.Balances)
        {
            Debug.Log(balance.CurrencyId + ":" + balance.Balance);
        }

        ssalInfo.text = result.Balances.Single(balance => balance.CurrencyId == "SSAL").Balance.ToString();


        items.Clear(); //클리어 하지 않으면 계속 쌓인다. 
        var invenResult = await EconomyService.Instance.PlayerInventory.GetInventoryAsync();
        items.AddRange(invenResult.PlayersInventoryItems);

        await FetchAllInventoryItems();
        int counter = 0;

        foreach (var item in items)
        {
            if (item.InventoryItemId == "GACHATICKET")//인벤토리 아이디가 GachaTicket 라면 ,
                                                      //GachaTicket -> 유니티 클라우드에 인벤토리 아이디가 GachaTicket여야함
            {
                counter++;
            }
        }
        gachatTicketInfo.text = counter.ToString();
    }
    async Task FetchAllInventoryItems()
    {
        items.Clear();

        GetInventoryOptions options = new GetInventoryOptions
        {
            ItemsPerFetch = 20 //기본은 20개로 가져오도록 하고
        };


        try
        {
            var invenResult = await EconomyService.Instance.PlayerInventory.GetInventoryAsync(options); //GetInventoryAsync () : 유니티가 우리한테 20개씩 줌
            items.AddRange(invenResult.PlayersInventoryItems);

            //20개를 가져오다가

            while (invenResult.HasNext) //아이템이 더 있다면
            {
                invenResult = await invenResult.GetNextAsync(); //더 가져오기
                items.AddRange(invenResult.PlayersInventoryItems);
            }
        }
        catch (RequestFailedException e)
        {
            Debug.Log(e);
        }

    }
    public void GetSsalPressed()
    {
        AddSsal(100);
    }
    async void AddSsal(int amount)
    {
        GetBalancesResult result = await EconomyService.Instance.PlayerBalances.GetBalancesAsync();

        long currentSsal = result.Balances.Single(balance => balance.CurrencyId == "SSAL").Balance;

        await EconomyService.Instance.PlayerBalances.SetBalanceAsync("SSAL", currentSsal + amount);

        GetCurrency();
    }

    public async void PurchaseGachaTicket() //버튼 이벤트로 추가.
    {
        MakeVirtualPurchaseResult result = await EconomyService.Instance.Purchases.MakeVirtualPurchaseAsync("SSALTOTHETICKET");

        GetCurrency();
    }
}
