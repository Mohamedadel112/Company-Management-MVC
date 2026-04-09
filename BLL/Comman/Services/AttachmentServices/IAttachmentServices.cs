using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Comman.Services.AttachmentServices
{
    public interface IAttachmentServices
    {
        public Task<string?> UploadAsync(IFormFile file, string FolderName);
        public bool Delete(string FilePath);
    }
}
