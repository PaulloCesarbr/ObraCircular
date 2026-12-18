const api = "";
const lista = document.getElementById("lista");
const mensagem = document.getElementById("mensagem");

async function carregarAnuncios() {
  mensagem.className = "alert alert-info";
  mensagem.textContent = "Carregando anúncios...";
  lista.innerHTML = "";
  const busca = encodeURIComponent(document.getElementById("busca").value);
  const cidade = encodeURIComponent(document.getElementById("cidade").value);
  try {
    const response = await fetch(`${api}/api/anuncios?busca=${busca}&cidade=${cidade}`);
    if (!response.ok) throw new Error("Não foi possível consultar os anúncios.");
    const anuncios = await response.json();
    mensagem.className = anuncios.length ? "d-none" : "alert alert-warning";
    mensagem.textContent = anuncios.length ? "" : "Nenhum anúncio encontrado.";
    lista.innerHTML = anuncios.map(a => `
      <div class="col-md-6 col-lg-4"><article class="card">
        ${a.fotoUrl ? `<img src="${escapeHtml(a.fotoUrl)}" class="card-img-top" alt="${escapeHtml(a.titulo)}" style="height:190px;object-fit:cover">` : ""}
        <div class="card-body d-flex flex-column">
          <span class="badge text-bg-success align-self-start">${escapeHtml(a.condicao)}</span>
          <h5 class="mt-2">${escapeHtml(a.titulo)}</h5><p class="text-secondary">${escapeHtml(a.descricao ?? "")}</p>
          <div class="price">R$ ${Number(a.preco).toLocaleString("pt-BR",{minimumFractionDigits:2})}</div>
          <div class="small text-secondary mt-2">${escapeHtml(a.cidade)} - ${escapeHtml(a.estado)} · ${a.quantidade} ${escapeHtml(a.unidade)}</div>
          <div class="small mt-auto pt-3">Anunciante: ${escapeHtml(a.vendedor)}</div>
        </div></article></div>`).join("");
  } catch (error) {
    mensagem.className = "alert alert-danger";
    mensagem.textContent = error.message;
  }
}
function escapeHtml(value) {
  return String(value).replace(/[&<>"']/g, c => ({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]));
}
document.getElementById("filtrar").addEventListener("click", carregarAnuncios);
carregarAnuncios();
