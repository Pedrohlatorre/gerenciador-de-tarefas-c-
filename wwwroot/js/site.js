//function abrirModal(elementoClicado) {
//    // 1. Pegar o modal
//    var modal = document.getElementById('modalDetalhes');

//    // 2. Pegar os dados dos atributos data-* do card clicado
//    var titulo = elementoClicado.getAttribute('data-titulo');
//    var situacao = elementoClicado.getAttribute('data-situacao');
//    var descricao = elementoClicado.getAttribute('data-descricao');
//    var dataInicio = elementoClicado.getAttribute('data-inicio');
//    var dataFim = elementoClicado.getAttribute('data-fim');

//    // 3. Preencher os campos dentro do modal
//    document.getElementById('m-titulo').innerText = titulo;
//    document.getElementById('m-situacao').innerText = situacao;
//    document.getElementById('m-descricao').innerText = descricao;
//    document.getElementById('m-data-inicio').innerText = dataInicio;
//    document.getElementById('m-data-fim').innerText = dataFim;

//    // Opcional: Mudar cor da situação baseado no texto (Exemplo)
//    var elSituacao = document.getElementById('m-situacao');
//    if (situacao === 'Concluído') {
//        elSituacao.style.backgroundColor = '#d4edda';
//        elSituacao.style.color = '#155724';
//    } else {
//        elSituacao.style.backgroundColor = '#fff3cd'; // Cor padrão
//        elSituacao.style.color = '#856404';
//    }

//    // 4. Mostrar o modal (display flex para centralizar com o CSS acima)
//    modal.style.display = 'flex';
//}

//function fecharModal() {
//    document.getElementById('modalDetalhes').style.display = 'none';
//}

//// Extra: Fechar ao clicar fora da caixa branca
//window.onclick = function (event) {
//    var modal = document.getElementById('modalDetalhes');
//    if (event.target == modal) {
//        fecharModal();
//    }
//}