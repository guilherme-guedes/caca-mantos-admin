import { Injectable } from '@angular/core';
import { Loja } from '../../models/loja';
import { SalvarLojaRequest } from '../../models/dto/salvar-loja-request';
import { TimeResumido } from '../../models/dto/time-resumido';
import { TemplateLoja } from '../../models/template-loja';

@Injectable({
  providedIn: 'root'
})
export class LojaMapperService {

  constructor() { }

  paraModelo(retornoAPI: any) : Loja{
    let loja: Loja = {} as Loja;
    Object.assign(loja, retornoAPI)
    return loja;
  }

  paraModelos(retornoAPI: any) : Loja[]{
    let lojas: Loja[] = [];
    Object.assign(lojas, retornoAPI);
    return lojas;
  }

  paraRequest(loja: Partial<Loja>): SalvarLojaRequest {
    return {
      nome: loja.nome ?? '',
      identificador: loja.identificador ?? '',
      parceira: loja.parceira ?? false,
      ativa: loja.ativa ?? true,
      times: this.extrairIds(loja.times),
      templates: (loja.templates ?? []).map((t: TemplateLoja) => ({
        id: t.id ?? null,
        idTemplate: t.idTemplate,
        site: t.site,
        urlBuscaTime: t.urlBuscaTime,
        ativo: t.ativo,
        versao: t.versao
      }))
    };
  }

  private extrairIds(itens: (string | TimeResumido)[] | undefined): string[] {
    if (!itens?.length) return [];
    return itens.map(item => typeof item === 'object' ? item.id : item);
  }
}
