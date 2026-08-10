import { Injectable } from '@angular/core';
import { Template } from '../../models/template';
import { SalvarTemplateRequest } from '../../models/dto/salvar-template-request';
import { Seletor } from '../../models/seletor';
import { TipoSeletor } from '../../models/tipo-seletor';

@Injectable({
  providedIn: 'root'
})
export class TemplateMapperService {

  paraModelo(retornoAPI: any): Template {
    const template: Template = {} as Template;
    Object.assign(template, retornoAPI);
    return template;
  }

  paraModelos(retornoAPI: any): Template[] {
    const templates: Template[] = [];
    Object.assign(templates, retornoAPI);
    return templates;
  }

  paraRequest(template: Partial<Template>): SalvarTemplateRequest {
    return {
      nome: template.nome ?? '',
      seletoresPaginacao: this.paraSeletoresRequest(template.seletoresPaginacao),
      seletoresGrupoProdutos: this.paraSeletoresRequest(template.seletoresGrupoProdutos),
      seletoresTitulo: this.paraSeletoresRequest(template.seletoresTitulo),
      seletoresUrl: this.paraSeletoresRequest(template.seletoresUrl),
      seletoresImagem: this.paraSeletoresRequest(template.seletoresImagem),
      seletoresPreco: this.paraSeletoresRequest(template.seletoresPreco),
      seletoresProdutoIndisponivel: this.paraSeletoresRequest(template.seletoresProdutoIndisponivel),
      seletoresSemResultados: this.paraSeletoresRequest(template.seletoresSemResultados),
      seletoresSemProximaPagina: this.paraSeletoresRequest(template.seletoresSemProximaPagina)
    };
  }

  private paraSeletoresRequest(seletores: Seletor[] | undefined) {
    return (seletores ?? []).map(s => ({
      tipo: typeof s.tipo === 'number' ? TipoSeletor[s.tipo] : String(s.tipo),
      expressao: s.expressao,
      prioridade: s.prioridade
    }));
  }
}
