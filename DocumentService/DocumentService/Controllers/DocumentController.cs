using DocumentService.Application.DTO;
using DocumentService.Application.Interface;
using DocumentService.Infrastructure.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace DocumentService.Controllers
{
    [Route("documents")]
    [ApiController]
    public class DocumentController : ControllerBase
    {

        IDocumentService service;

        public DocumentController(IDocumentService service)
        {
            this.service = service;
        }

        [HttpGet]
        [Route("getall")]
        public async Task<ActionResult<List<DocumentsDTO2>>> GetAllDocument()
        {
            var docs = await service.getAllDocuments(new DocumentsDTO2());
            return Ok(ApiResponse<List<DocumentsDTO2>>.SuccessResponse(docs,"Documents Fetched Successfully"));
        }
        


        [HttpGet]
        [Route(("getByid/{id}"))]
        public async Task<ActionResult<ApiResponse<DocumentsDTO2>>> GetDocumentById(int id)
        {
            var doc = await service.getDocumentsById(id);
            if (doc == null)
                return NotFound(ApiResponse<string>.ErrorResponse("Document not found"));

            return Ok(ApiResponse<DocumentsDTO2>.SuccessResponse(doc, "Document fetched successfully"));

        }


        [HttpPost]
        [Route("addDocument")]
        public async Task<IActionResult> AddDocument([FromForm] DocumentsDTO model)
        {
            await service.AddDocument(model);
            return Ok(ApiResponse<DocumentsDTO>.SuccessResponse(model, "Document uploaded successfully"));
        }




        [HttpPut]
        [Route("updateDocument/{id}")]
        public async Task<IActionResult> UpdateDocument(int id, [FromForm] UpdateDocumentDTO d)
        {
            await service.UpdateDocument(id, d);

            return Ok(ApiResponse<UpdateDocumentDTO>.SuccessResponse(d, "Document updated successfully"));
        }





        [HttpDelete]
        [Route("deleteDocument/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await service.DeleteDocument(id);

            return Ok(ApiResponse<int>.SuccessResponse(id, "Document deleted successfully"));
        }


        //public async Task<IActionResult> AddDocument(DocumentsDTO d)
        //{
        //    await service.AddDocument(d);
        //    return Ok();
        //}




        //[HttpPut]
        //[Route("updateDocument")]
        //public async Task<IActionResult> UpdateDocument(UpdateDocumentDTO d)
        //{
        //    await service.UpdateDocument(d);
        //    return NoContent();
        //}



        //[HttpPut]
        //[Route("updateDocument")]
        //public async Task<IActionResult> UpdateDocument(int id, [FromForm] UpdateDocumentDTO d)
        //{
        //    await service.UpdateDocument(id, d);
        //    return Ok(ApiResponse<DocumentsDTO2>.SuccessResponse("Document updated successfully"));
        //}


        //[HttpDelete("deleteDocument/{id}")]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    await service.DeleteDocument(id);
        //    return NoContent();
        //}



    }
}

