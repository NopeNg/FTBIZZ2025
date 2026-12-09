using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.JobTran;
using Main;
using Share.Hrm.Hr;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Document_FilestreamRepository : IRepository<Hr_Document_Filestream>
    {
        Task<FileStreamDto> GetByFrkeyAndDocType(string docTypeId, Guid frKey);
    }
    public class Hr_Document_FilestreamRepository : Repository<Hr_Document_Filestream>, IHr_Document_FilestreamRepository
    {
        public Hr_Document_FilestreamRepository(FTSMain FtsMain) : base(FtsMain) { }

        public virtual async Task<FileStreamDto> GetByFrkeyAndDocType(string docTypeId, Guid frKey)
        {
            List<FileStreamDto> entity = new();
            // 1. Định nghĩa SQL
            string sql = $@"
                SELECT 
                    PR_KEY, FR_KEY, DOCUMENT_TYPE_ID, NAME_FILE, FILE_TYPE, NAME_FILE_FTP
                FROM HR_DOCUMENT_FILESTREAM 
                WHERE DOCUMENT_TYPE_ID = @DOCUMENT_TYPE_ID AND FR_KEY = @FR_KEY  ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "@DOCUMENT_TYPE_ID", DbType.String, docTypeId);
            _ftsMain.DbMain.AddParameter(cmd, "@FR_KEY", DbType.Guid, frKey);
            
            var entities = await _ftsMain.DbMain.LoadEntitiesAsync<FileStreamDto>(cmd);
            return entities.FirstOrDefault()!;
        }

    }
}
