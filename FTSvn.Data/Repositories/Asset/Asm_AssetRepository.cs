using FTSvn.Data.Entities.Asset;
using Main;
using Main.Extensions;
using Share.Asset;
using Share.Auth;
using Share.Incosaf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.Asset
{
    public class Asm_AssetRepository: Repository<Asm_Assets>, IAsm_AssetRepository
    {
        public Asm_AssetRepository(FTSMain FtsMain) : base(FtsMain) { }
        public async Task<Asm_AssetsModel> GetAssetsAsync(string Asset_ID)
        {
            var parameters = new Dictionary<string, object>
            {
                { "ASSETS_ID", Asset_ID }
            }; 
            if (string.IsNullOrWhiteSpace(Asset_ID) || string.IsNullOrEmpty(Asset_ID))
                throw new ArgumentException("MSG_ASSET_INVALID");

            const string sql = $@"select ASM.*, ORG.PR_ORGANIZATION_NAME, BLOCK_NAME, ASSETS_STATUS_NAME, GROUP_NAME from ASM_ASSETS ASM
                                    left join ASM_ASSETS_LOCATION LOCATION on LOCATION.ASSETS_ID = ASM.ASSETS_ID
                                    LEFT JOIN DM_PR_HR_ORGANIZATION ORG on ORG.PR_ORGANIZATION_ID = ASM.PR_ORGANIZATION_ID
                                    LEFT JOIN OFM_BLOCK BLOCK on BLOCK.BLOCK_ID= LOCATION.BLOCK_ID
                                    LEFT JOIN ASM_DM_ASSETS_STATUS ASTATUS on ASTATUS.ASSETS_STATUS_ID = ASM.ASSETS_STATUS_ID
                                    LEFT JOIN ASM_DM_ASSETS_GROUP GR on GR.GROUP_ID = ASSETS_GROUP_ID
                                    WHERE ASM.ASSETS_ID = @ASSETS_ID ";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "ASSETS_ID", DbType.String, Asset_ID);
            List<Asm_AssetsModel> list_Asset = await _ftsMain.DbMain.LoadEntitiesAsync<Asm_AssetsModel>(cmd);
            if (list_Asset != null && list_Asset.Count > 0)
            {
                return list_Asset[0];
            }
            return null!;
        }

        public async Task<List<Asm_AssetsModel>> GetListAssetAsync()
        {
            const string sql = $@"select ASM.*, ORG.PR_ORGANIZATION_NAME, BLOCK_NAME, ASSETS_STATUS_NAME, GROUP_NAME, EMPLOYEE_NAME EMPLOYEE_NAME_MANAGER
                                    from ASM_ASSETS ASM
                                    left join ASM_ASSETS_LOCATION LOCATION on LOCATION.ASSETS_ID = ASM.ASSETS_ID
                                    LEFT JOIN DM_PR_HR_ORGANIZATION ORG on ORG.PR_ORGANIZATION_ID = ASM.PR_ORGANIZATION_ID
                                    LEFT JOIN OFM_BLOCK BLOCK on BLOCK.BLOCK_ID= LOCATION.BLOCK_ID
                                    LEFT JOIN ASM_DM_ASSETS_STATUS ASTATUS on ASTATUS.ASSETS_STATUS_ID = ASM.ASSETS_STATUS_ID
                                    LEFT JOIN ASM_DM_ASSETS_GROUP GR on GR.GROUP_ID = ASSETS_GROUP_ID
                                    LEFT JOIN HR_EMPLOYEE_INFO_VIEW INFOS on INFOS.EMPLOYEE_ID = EMPLOYEE_ID_MANAGER";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            var result = await _ftsMain.DbMain.LoadEntitiesAsync<Asm_AssetsModel>(cmd);
            return result.ToList();
        }
        public override async Task<List<TView>> GetPagingAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class
        {
            int skip = parameters?.GetValue<int>("Skip", -1) ?? -1;
            int take = parameters?.GetValue<int>("Take", -1) ?? -1;
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");
            var getCommand = await GetConditions(parameters);
            string values = (parameters.TryGetValue("keyword", out object? value_list) && value_list != null)
                    ? value_list.ToString()!
                    : string.Empty;
            if (!string.IsNullOrEmpty(values))
            {
                getCommand.sqlClause += " AND ASM.ASSETS_GROUP_ID = @ASSETS_GROUP_ID";
            }
            string sql = $@"select ASM.*, ORG.PR_ORGANIZATION_NAME, BLOCK_NAME, ASSETS_STATUS_NAME, GROUP_NAME, EMPLOYEE_NAME EMPLOYEE_NAME_MANAGER
                                    from ASM_ASSETS ASM
                                    left join ASM_ASSETS_LOCATION LOCATION on LOCATION.ASSETS_ID = ASM.ASSETS_ID
                                    LEFT JOIN DM_PR_HR_ORGANIZATION ORG on ORG.PR_ORGANIZATION_ID = ASM.PR_ORGANIZATION_ID
                                    LEFT JOIN OFM_BLOCK BLOCK on BLOCK.BLOCK_ID= LOCATION.BLOCK_ID
                                    LEFT JOIN ASM_DM_ASSETS_STATUS ASTATUS on ASTATUS.ASSETS_STATUS_ID = ASM.ASSETS_STATUS_ID
                                    LEFT JOIN ASM_DM_ASSETS_GROUP GR on GR.GROUP_ID = ASSETS_GROUP_ID
                                    LEFT JOIN HR_EMPLOYEE_INFO_VIEW INFOS on INFOS.EMPLOYEE_ID = EMPLOYEE_ID_MANAGER
                {getCommand.sqlClause}
                {(take == 0
                    ? " AND 1 = 0 "
                    : " ORDER BY START_DATE_USED OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY ")}
            ";
            DbCommand cmd = getCommand.cmd;
            cmd.CommandText = sql;
            if (!string.IsNullOrEmpty(values))
            {
                _ftsMain.DbMain.AddParameter(cmd, "ASSETS_GROUP_ID", DbType.String, values);
            }
            return await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
        }
    }
}
