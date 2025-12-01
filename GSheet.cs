using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace STPL_ATS
{
    class GSheet
    {

        private static readonly string[] Scopes = { SheetsService.Scope.SpreadsheetsReadonly };
        private static readonly string ApplicationName = "My Google Sheets App";

        // 🔹 Helper to load embedded JSON
        private static async Task<UserCredential> GetCredentialFromEmbeddedJson()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "STPL_ATS.credentials.json"; // Replace with actual namespace + file name

            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    throw new Exception("Embedded credentials.json not found. Check Build Action and name.");

                return await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    Scopes,
                    "user",
                    CancellationToken.None
                );
            }
        }

        // 🔹 Function to call
        public static async Task<IList<IList<object>>> ReadSheetAsync(string spreadsheetId, string sheetRange)
        {
            var credential = await GetCredentialFromEmbeddedJson();

            var service = new SheetsService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName,
            });

            var request = service.Spreadsheets.Values.Get(spreadsheetId, sheetRange);
            var response = await request.ExecuteAsync();

            return response.Values;
        }

        public static async Task AppendRowAsync(string spreadsheetId, string cell, IList<object> rowData)
        {
            var credential = await GetCredentialFromEmbeddedJson(); // same as before

            var service = new SheetsService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName,                
            });

            var valueRange = new ValueRange
            {
                Values = new List<IList<object>> { rowData }
            };

            var appendRequest = service.Spreadsheets.Values.Append(valueRange, spreadsheetId, cell);
            appendRequest.ValueInputOption = SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.RAW;

            var response = await appendRequest.ExecuteAsync();
        }
    }
}