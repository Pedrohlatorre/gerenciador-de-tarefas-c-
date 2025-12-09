using System.Diagnostics;
using GerenciadorDeTarefas.Context;
using GerenciadorDeTarefas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.FileProviders.Physical;

namespace GerenciadorDeTarefas.Controllers
{
    public class HomeController : Controller
    {
        private readonly GdtContext _context;
        public HomeController(GdtContext context)
        {
            _context = context;
        }
        public IActionResult Index(int? idCartao)
        {
            var listas = _context.Listas
                .Include(l => l.Cartoes.OrderBy(c => c.Posicao))
                .ThenInclude(e => e.Etiquetas)
                .OrderBy(l => l.Posicao)
                .ToList();

            if (idCartao != null)
            {
                var cartaoSelecionado = _context.Cartoes
                    .Include(e => e.Etiquetas)
                    .FirstOrDefault(c => c.Id == idCartao);

                ViewBag.CartaoParaAbrir = cartaoSelecionado;

                ViewBag.TodasAsListas = listas;
            }

            return View(listas);
        }
        [HttpPost]
        public IActionResult CriarLista(List lista)
        {
            if (ModelState.IsValid)
            {
                lista.Posicao = _context.Listas.Count() + 1;

                _context.Listas.Add(lista);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult CriarCartao(Card cartao)
        {
            if (ModelState.IsValid)
            {
                cartao.Posicao = _context.Cartoes.Count() + 1;

                _context.Cartoes.Add(cartao);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult AtualizarCartao(Card cartaoAtualizado)
        {
            var cartaoNoBanco = _context.Cartoes.Find(cartaoAtualizado.Id);

            if (cartaoNoBanco != null)
            {
                cartaoNoBanco.Titulo = cartaoAtualizado.Titulo;
                cartaoNoBanco.Descricao = cartaoAtualizado.Descricao;
                cartaoNoBanco.DataInicio = cartaoAtualizado.DataInicio;
                cartaoNoBanco.DataFim = cartaoAtualizado.DataFim;

                if (cartaoNoBanco.ListaId != cartaoAtualizado.ListaId)
                {
                    cartaoNoBanco.ListaId = cartaoAtualizado.ListaId;
                }

                _context.Cartoes.Update(cartaoNoBanco);
                _context.SaveChanges();
            }

            return RedirectToAction("Index", new { idCartao = cartaoAtualizado.Id });
        }
        [HttpPost]
        public IActionResult ExcluirCartao(int id)
        {
            var cartao = _context.Cartoes.Find(id);

            if (cartao != null)
            {
                _context.Cartoes.Remove(cartao);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult AdicionarEtiqueta(int idCartao, string nomeEtiqueta, string corEtiqueta)
        {
            var etiqueta = _context.Etiquetas.FirstOrDefault(e => e.Nome == nomeEtiqueta);

            if (etiqueta == null)
            {
                etiqueta = new Etiqueta { Nome = nomeEtiqueta, Cor = corEtiqueta };
                _context.Etiquetas.Add(etiqueta);
                _context.SaveChanges();
            }

            var cartao = _context.Cartoes.Include(c => c.Etiquetas).FirstOrDefault(c => c.Id == idCartao);

            if (cartao != null)
            {
                if (!cartao.Etiquetas.Any(e => e.Id == etiqueta.Id));
                {
                    cartao.Etiquetas.Add(etiqueta);
                    _context.SaveChanges();
                }
            }

            return RedirectToAction("Index", new { idCartao = idCartao });
        }
        [HttpPost]
        public IActionResult RemoverEtiqueta(int idCartao, int idEtiqueta)
        {
            var cartao = _context.Cartoes.Include(c => c.Etiquetas).FirstOrDefault(c => c.Id == idCartao);

            if (cartao != null)
            {
                var etiquetaParaRemover = cartao.Etiquetas.FirstOrDefault(e => e.Id == idEtiqueta);

                if (etiquetaParaRemover != null)
                {
                    cartao.Etiquetas.Remove(etiquetaParaRemover);
                    _context.SaveChanges();
                }
            }

            return RedirectToAction("Index", new { idCartao = idCartao });
        }
    }
}
