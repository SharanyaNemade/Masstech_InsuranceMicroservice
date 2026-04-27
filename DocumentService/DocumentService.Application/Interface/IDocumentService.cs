using DocumentService.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentService.Application.Interface
{
    public interface IDocumentService
    {
        Task AddDocument(DocumentsDTO d);

        Task<DocumentsDTO2> getDocumentsById(int id);


        Task<List<DocumentsDTO2>> getAllDocuments(DocumentsDTO2 d);

        Task UpdateDocument(int id, UpdateDocumentDTO d);

        Task DeleteDocument(int id);
    }
}
