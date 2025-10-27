using GerenciadorTarefasApi.Infra.DTOs;
using GerenciadorTarefasApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GerenciadorTarefasApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarefasController : ControllerBase
    {
        private readonly ITarefaService _tarefaService;
        private readonly IDetalhesTarefaService _detalhesTarefaService;

        public TarefasController(ITarefaService tarefaService, IDetalhesTarefaService detalhesTarefaService)
        {
            _tarefaService = tarefaService;
            _detalhesTarefaService = detalhesTarefaService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<TarefaDto>> GetAll()
        {
            try
            {
                var tarefas = _tarefaService.ObterTodos();
                return Ok(tarefas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public ActionResult<TarefaDto> GetById(int id)
        {
            try
            {
                var tarefa = _tarefaService.ObterPorId(id);
                if (tarefa == null)
                    return NotFound($"Tarefa com ID {id} não encontrada");

                return Ok(tarefa);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpGet("usuario/{usuarioId}")]
        public ActionResult<List<TarefaDto>> GetByUsuarioId(int usuarioId)
        {
            try
            {
                var tarefas = _tarefaService.ObterUsuarioPorId(usuarioId);
                return Ok(tarefas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpPost]
        public ActionResult<TarefaDto> Create(CriarTarefaDto tarefaDto)
        {
            try
            {
                var novaTarefa = _tarefaService.Adicionar(tarefaDto);
                return CreatedAtAction(nameof(GetById), new { id = novaTarefa.Id }, novaTarefa);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public ActionResult<TarefaDto> Update(int id, AtualizarTarefaDto tarefaDto)
        {
            try
            {
                var tarefaAtualizada = _tarefaService.Atualizar(id, tarefaDto);
                return Ok(tarefaAtualizada);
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
                var resultado = _tarefaService.Remover(id);
                if (!resultado)
                    return NotFound($"Tarefa com ID {id} não encontrada");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpGet("{tarefaId}/detalhes")]
        public ActionResult<DetalhesTarefaDto> GetDetalhes(int tarefaId)
        {
            try
            {
                var detalhes = _detalhesTarefaService.ObterPorId(tarefaId);
                if (detalhes == null)
                    return NotFound($"Detalhes para tarefa com ID {tarefaId} não encontrados");

                return Ok(detalhes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpPost("{tarefaId}/detalhes")]
        public ActionResult<DetalhesTarefaDto> CreateDetalhes(int tarefaId, CriarDetalhesTarefaDto detalhesTarefaDto)
        {
            try
            {
                var novosDetalhes = _detalhesTarefaService.Adicionar(tarefaId, detalhesTarefaDto);
                return CreatedAtAction(nameof(GetDetalhes), new { tarefaId }, novosDetalhes);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("não encontrada"))
                    return NotFound(ex.Message);

                if (ex.Message.Contains("Já existem detalhes"))
                    return Conflict(ex.Message);

                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpPut("{tarefaId}/detalhes")]
        public ActionResult<DetalhesTarefaDto> UpdateDetalhes(int tarefaId, CriarDetalhesTarefaDto detalhesTarefaDto)
        {
            try
            {
                var detalhesAtualizados = _detalhesTarefaService.Atualizar(tarefaId, detalhesTarefaDto);
                return Ok(detalhesAtualizados);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("não encontrados"))
                    return NotFound(ex.Message);

                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpDelete("{tarefaId}/detalhes")]
        public ActionResult DeleteDetalhes(int tarefaId)
        {
            try
            {
                var resultado = _detalhesTarefaService.Remover(tarefaId);
                if (!resultado)
                    return NotFound($"Detalhes para tarefa com ID {tarefaId} não encontrados");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
    }
}