import { TimeResumido } from "./dto/time-resumido";
import { TemplateLoja } from "./template-loja";

export interface Loja {
  id: string;
  nome: string;
  identificador: string;
  parceira: boolean;
  ativa: boolean;
  times: TimeResumido[];
  templates: TemplateLoja[];
}
