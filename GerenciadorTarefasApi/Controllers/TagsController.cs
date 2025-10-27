using GerenciadorTarefasApi.Infra.DTOs;
using GerenciadorTarefasApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorTarefasApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        [HttpGet]
        public ActionResult<List<TagDto>> GetAll()
        {
            try
            {
                var tags = _tagService.ObterTodos();
                return Ok(tags);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public ActionResult<TagDto> GetById(int id)
        {
            try
            {
                var tag = _tagService.ObterPorId(id);
                if (tag == null)
                    return NotFound($"Tag com ID {id} não encontrada");

                return Ok(tag);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpPost]
        public ActionResult<TagDto> Create(CriarTagDto tagDto)
        {
            try
            {
                var novaTag = _tagService.Adicionar(tagDto);
                return CreatedAtAction(nameof(GetById), new { id = novaTag.IdTag }, novaTag);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public ActionResult<TagDto> Update(int id, CriarTagDto tagDto)
        {
            try
            {
                var tagAtualizada = _tagService.Atualizar(id, tagDto);
                return Ok(tagAtualizada);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("não encontrada"))
                    return NotFound(ex.Message);

                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                var resultado = _tagService.Remover(id);
                if (!resultado)
                    return NotFound($"Tag com ID {id} não encontrada");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
    }
}