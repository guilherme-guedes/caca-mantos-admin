import { Injectable } from '@angular/core';
import { environment } from '../../environment/environment';
import { HttpClient, HttpParams } from '@angular/common/http';
import { SalvarLojaRequest } from '../../models/dto/salvar-loja-request';

@Injectable({
  providedIn: 'root'
})
export class LojaService {
  private endpoint: string = 'lojas';
  private urlBase: string = environment.urlAPI;

  constructor(private readonly httpClient: HttpClient) {}

  obter(id: string){
    return this.httpClient.get(`${this.urlBase}/${this.endpoint}/${id}`);
  }

  consultar(pagina: number,
                tamanhoPagina: number,
                trecho: string = "",
                ativa: boolean | null = null,
                parceira: boolean | null = null){
    let params = new HttpParams()
      .set('pagina', pagina)
      .set('quantidade', tamanhoPagina)
      .set('trecho', trecho);

    if (ativa !== null)
      params = params.set('ativa', ativa);
    if (parceira !== null)
      params = params.set('parceira', parceira);

    return this.httpClient.get(`${this.urlBase}/${this.endpoint}`, { params });
  }

  criar(body: SalvarLojaRequest) {
    return this.httpClient.post(`${this.urlBase}/${this.endpoint}`, body);
  }

  atualizar(id: string, body: SalvarLojaRequest) {
    return this.httpClient.put(`${this.urlBase}/${this.endpoint}/${id}`, body);
  }

  deletar(id: string) {
    return this.httpClient.delete(`${this.urlBase}/${this.endpoint}/${id}`);
  }
}
