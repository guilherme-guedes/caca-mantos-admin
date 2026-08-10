import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environment/environment';
import { SalvarTemplateRequest } from '../../models/dto/salvar-template-request';

@Injectable({
  providedIn: 'root'
})
export class TemplateService {
  private endpoint: string = 'templates';
  private urlBase: string = environment.urlAPI;

  constructor(private readonly httpClient: HttpClient) {}

  obter(id: number) {
    return this.httpClient.get(`${this.urlBase}/${this.endpoint}/${id}`);
  }

  consultar(pagina: number, tamanhoPagina: number) {
    return this.httpClient.get(`${this.urlBase}/${this.endpoint}?pagina=${pagina}&quantidade=${tamanhoPagina}`);
  }

  criar(body: SalvarTemplateRequest) {
    return this.httpClient.post(`${this.urlBase}/${this.endpoint}`, body);
  }

  atualizar(id: number, body: SalvarTemplateRequest) {
    return this.httpClient.put(`${this.urlBase}/${this.endpoint}/${id}`, body);
  }

  deletar(id: number) {
    return this.httpClient.delete(`${this.urlBase}/${this.endpoint}/${id}`);
  }
}
