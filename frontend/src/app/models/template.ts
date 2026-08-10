import { Seletor } from "./seletor";

export interface Template {
  id: number;
  nome: string;
  seletoresPaginacao: Seletor[];
  seletoresGrupoProdutos: Seletor[];
  seletoresTitulo: Seletor[];
  seletoresUrl: Seletor[];
  seletoresImagem: Seletor[];
  seletoresPreco: Seletor[];
  seletoresProdutoIndisponivel: Seletor[];
  seletoresSemResultados: Seletor[];
  seletoresSemProximaPagina: Seletor[];
}
