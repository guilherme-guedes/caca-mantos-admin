import { Injectable } from '@angular/core';
import { Time } from '../../models/time';
import { SalvarTimeRequest } from '../../models/dto/salvar-time-request';
import { TimeResumido } from '../../models/dto/time-resumido';

@Injectable({
  providedIn: 'root'
})
export class TimeMapperService {

  constructor() { }

  paraModelo(retornoAPI: any) : Time{
    let time: Time = {} as Time;
    Object.assign(time, retornoAPI)
    return time;
  }

  paraModelos(retornoAPI: any) : Time[]{
    let times: Time[] = [];
    Object.assign(times, retornoAPI);
    return times;
  }

  paraRequest(time: Partial<Time>): SalvarTimeRequest {
    return {
      nome: time.nome ?? '',
      identificador: time.identificador ?? '',
      nomeBusca: time.nomeBusca ?? '',
      termos: time.termos ?? [],
      destaque: time.destaque ?? false,
      ativo: time.ativo ?? true,
      principal: time.principal ?? true,
      homonimos: this.extrairIds(time.homonimos),
      timePrincipal: this.extrairId(time.timePrincipal)
    };
  }

  private extrairIds(itens: (string | TimeResumido)[] | undefined): string[] {
    if (!itens?.length) return [];
    return itens.map(item => typeof item === 'object' ? item.id : item);
  }

  private extrairId(item: string | TimeResumido | null | undefined): string {
    if (!item) return '';
    return typeof item === 'object' ? item.id : item;
  }
}
