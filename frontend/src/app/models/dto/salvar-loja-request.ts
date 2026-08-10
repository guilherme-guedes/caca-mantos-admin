import { TemplateLojaRequest } from "./template-loja-request";

export interface SalvarLojaRequest {
  nome: string;
  identificador: string;
  parceira: boolean;
  ativa: boolean;
  times: string[];
  templates: TemplateLojaRequest[];
}
