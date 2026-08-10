import { Template } from "./template";

export interface TemplateLoja {
  id: number;
  idLoja: string;
  idTemplate: number;
  site: string;
  urlBuscaTime: string;
  ativo: boolean;
  versao: number;
  template: Template | null;
}
