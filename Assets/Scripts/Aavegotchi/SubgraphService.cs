using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public static class SubgraphService
{
    private const string Endpoint =
        "https://api.goldsky.com/api/public/project_cmh3flagm0001r4p25foufjtt/subgraphs/aavegotchi-core-base/prod/gn";

    private const string QueryTemplate =
        "{ aavegotchis(first: 1000, where: { owner: \"{ADDRESS}\", status: 3 }) " +
        "{ id name hauntId collateral numericTraits equippedWearables baseRarityScore modifiedRarityScore } }";

    public static IEnumerator FetchGotchis(
        string ownerAddress,
        Action<List<SubgraphGotchi>> onSuccess,
        Action<string> onError)
    {
        var query = QueryTemplate.Replace("{ADDRESS}", ownerAddress.ToLower());
        var body = JsonUtility.ToJson(new GraphQLRequest { query = query });
        var bodyBytes = Encoding.UTF8.GetBytes(body);

        using var request = new UnityWebRequest(Endpoint, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyBytes);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            onError?.Invoke(request.error);
            yield break;
        }

        try
        {
            var response = JsonUtility.FromJson<SubgraphResponse>(request.downloadHandler.text);
            onSuccess?.Invoke(response?.data?.aavegotchis ?? new List<SubgraphGotchi>());
        }
        catch (Exception e)
        {
            onError?.Invoke($"Parse error: {e.Message}");
        }
    }

    [Serializable]
    private class GraphQLRequest
    {
        public string query;
    }
}
