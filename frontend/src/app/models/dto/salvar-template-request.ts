import { SeletorRequest } from "./seletor-request";

export interface SalvarTemplateRequest {
  nome: string;
  seletoresPaginacao: SeletorRequest[];
  seletoresGrupoProdutos: SeletorRequest[];
  seletoresTitulo: SeletorRequest[];
  seletoresUrl: SeletorRequest[];
  seletoresImagem: SeletorRequest[];
  seletoresPreco: SeletorRequest[];
  seletoresProdutoIndisponivel: SeletorRequest[];
  seletoresSemResultados: SeletorRequest[];
  seletoresSemProximaPagina: SeletorRequest[];
}
