using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Comman.Services.AttachmentServices
{
    public class AttachmentServices : IAttachmentServices
    {
        public readonly List<string> _allowedExtention = new List<string>() { ".jpg" , ".png", ".jpeg" };

        public const int _MaxSize = 10_485_760;


        public async Task<string?> UploadAsync(IFormFile file, string FolderName)
        {
            //1- Validate on Type Of Extentions 
            
            var extentions = Path.GetExtension(file.FileName);
            if(!_allowedExtention.Contains(extentions))
                return null;    
            
            //2- Validate on Max Size
            
            if(file.Length > _MaxSize) return null;
            
            //3- Get Located Folder Path
            //
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\files",FolderName);
            
            //4- Set Unique File Name

            var filename= $"{Guid.NewGuid()}{extentions}";

            //5- Get File Path [Folderpath + filename]

            var FilePath= Path.Combine(folderPath, filename);

            //6- Save File as Stream [data per Time]

            using var filestream = new FileStream(FilePath, FileMode.Create);

            //7- Copy File to The Stream

            await file.CopyToAsync(filestream);

            //8- Return file Name

            return filename;
        }


        public bool Delete(string FilePath)
        {
            if(File.Exists(FilePath))
            { 
                File.Delete(FilePath);
                return true;
            }
            return false;
        }

    }
}
