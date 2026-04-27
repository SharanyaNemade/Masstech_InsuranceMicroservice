using AutoMapper;
using DocumentService.Application.DTO;
using DocumentService.Application.Interface;
using DocumentService.Domain.Models;
using DocumentService.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentService.Infrastructure.Service
{
    public class DocumentsService : IDocumentService
    {

        ApplicationDbContext db;
        IMapper mapper;
        IWebHostEnvironment env;
        IFileService fileService;

        public DocumentsService(ApplicationDbContext db, IMapper mapper, IWebHostEnvironment env, IFileService fileService)
        {
            this.db = db;
            this.mapper = mapper;
            this.env = env;
            this.fileService = fileService;
        }




        public async Task AddDocument(DocumentsDTO d)
        {
            if (d.File == null || d.File.Length == 0)
                throw new Exception("File is required");

            // 1. Extract original file name
            string originalFileName = Path.GetFileName(d.File.FileName);

            // 2. Extract file extension (type)
            string extension = Path.GetExtension(d.File.FileName).ToLower();

            // OR use MIME type (more accurate)
            string mimeType = d.File.ContentType;

            // 3. Upload file
            string filePath = await fileService.UploadFile(d.File, "Content/Document");

            // 4. Save in DB
            var entity = new Documents
            {
                document_name = originalFileName,     
                document_type = extension,           
                document_path = filePath,
                policy_id = d.policy_id,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            };

            await db.documents.AddAsync(entity);
            await db.SaveChangesAsync();
        }




        public async Task<string> UploadFile(IFormFile file, string folderName)
        {
            string rootPath = env.WebRootPath;

            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

            string folderPath = Path.Combine(rootPath, folderName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fullPath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine(folderName, fileName); // return relative path
        }



        //public async Task DeleteDocument(int id)
        // {
        //    var doc = await db.documents.FindAsync(id);
        //    if (doc != null)
        //    {
        //        db.documents.Remove(doc);
        //        await db.SaveChangesAsync();
        //    }
        //}


        public async Task DeleteDocument(int id)
        {
            var doc = await db.documents.FindAsync(id);

            if (doc == null)
                throw new Exception("Document not found");

            // Soft delete with local time
            doc.DeleteAt = DateTime.Now;
            doc.DeleteBy = "System";

            await db.SaveChangesAsync();
        }

        public async Task<List<DocumentsDTO2>> getAllDocuments(DocumentsDTO2 d)
        {

            var docs = await db.documents.ToListAsync();
            return mapper.Map<List<DocumentsDTO2>>(docs);
        }



        //  Old Document 

        //public async Task<DocumentsDTO2> getDocumentsById(int id)
        //{
        //    var doc = await db.documents.FindAsync(id);
        //    var resDto = mapper.Map<DocumentsDTO2>(doc);
        //    return resDto;
        //}


        public async Task<DocumentsDTO2> getDocumentsById(int id)
        {
            var doc = await db.documents.FindAsync(id);

            if (doc == null)
                throw new KeyNotFoundException("Document not found");

            return mapper.Map<DocumentsDTO2>(doc);
        }


        public async Task UpdateDocument(int id, UpdateDocumentDTO d)
        {
            var existingDoc = await db.documents.FindAsync(id);

            if (existingDoc == null)
                throw new Exception("Document not found");

            // Update policy_id
            existingDoc.policy_id = d.policy_id;

            // If new file is uploaded
            if (d.File != null && d.File.Length > 0)
            {
                // Delete old file (safe delete)
                if (!string.IsNullOrWhiteSpace(existingDoc.document_path))
                {
                    try
                    {
                        string oldPath = Path.Combine(env.WebRootPath, existingDoc.document_path);

                        if (File.Exists(oldPath))
                        {
                            File.Delete(oldPath);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Optional: log instead of breaking the update
                        Console.WriteLine($"File delete failed: {ex.Message}");
                    }
                }

                // Extract file details
                string originalFileName = Path.GetFileName(d.File.FileName);
                string extension = Path.GetExtension(d.File.FileName).ToLower();

                // Upload new file
                string filePath = await fileService.UploadFile(d.File, "Content/Document");

                // Update fields
                existingDoc.document_name = originalFileName;
                existingDoc.document_type = extension;   // consistent with Add
                existingDoc.document_path = filePath;
            }

            // Use UTC (recommended)
            var ist = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            existingDoc.UpdatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ist);
            existingDoc.UpdatedBy = "System";

            await db.SaveChangesAsync();
        }




        //public async Task UpdateDocument(int id,UpdateDocumentDTO d)
        //{
        //    var existingDoc = await db.documents.FindAsync(id); // FIXED

        //    if (existingDoc == null)
        //        throw new Exception("Document not found");

        //    // Update policy_id
        //    existingDoc.policy_id = d.policy_id;

        //    // If new file is uploaded
        //    if (d.File != null && d.File.Length > 0)
        //    {
        //        // Delete old file (important)
        //        if (!string.IsNullOrEmpty(existingDoc.document_path))
        //        {
        //            string oldPath = Path.Combine(env.WebRootPath, existingDoc.document_path);
        //            if (File.Exists(oldPath))
        //            {
        //                File.Delete(oldPath);
        //            }
        //        }

        //        // Extract file details
        //        string originalFileName = Path.GetFileName(d.File.FileName);
        //        string extension = Path.GetExtension(d.File.FileName).ToLower();

        //        // Upload new file
        //        string filePath = await fileService.UploadFile(d.File, "Content/Document");

        //        // Update fields
        //        existingDoc.document_name = originalFileName;
        //        existingDoc.document_type = extension;   // FIXED HERE
        //        existingDoc.document_path = filePath;
        //    }

        //    existingDoc.UpdatedAt = DateTime.UtcNow;
        //    existingDoc.UpdatedBy = "System";

        //    await db.SaveChangesAsync(); 
        //}

    }
}
