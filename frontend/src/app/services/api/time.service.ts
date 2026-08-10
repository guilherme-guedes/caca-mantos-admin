import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environment/environment';
import { SalvarTimeRequest } from '../../models/dto/salvar-time-request';

@Injectable({
  providedIn: 'root'
})
export class TimeService {
  private endpoint: string = 'times';
  private urlBase: string = environment.urlAPI;

  constructor(private readonly httpClient: HttpClient) {}

  obter(id: string){
    return this.httpClient.get(`${this.urlBase}/${this.endpoint}/${id}`);
  }

  consultar(pagina: number,
                tamanhoPagina: number,
                trecho: string = "",
                destaque: boolean | null = null,
                ativo: boolean | null = null,
                principal: boolean | null = null){
    let params = new HttpParams()
      .set('pagina', pagina)
      .set('quantidade', tamanhoPagina)
      .set('trecho', trecho);

    if (destaque !== null)
      params = params.set('destaque', destaque);
    if (ativo !== null)
      params = params.set('ativo', ativo);
    if (principal !== null)
      params = params.set('principal', principal);

    return this.httpClient.get(`${this.urlBase}/${this.endpoint}`, { params });
  }

  criar(body: SalvarTimeRequest) {
    return this.httpClient.post(`${this.urlBase}/${this.endpoint}`, body);
  }

  atualizar(id: string, body: SalvarTimeRequest) {
    return this.httpClient.put(`${this.urlBase}/${this.endpoint}/${id}`, body);
  }

  deletar(id: string) {
    return this.httpClient.delete(`${this.urlBase}/${this.endpoint}/${id}`);
  }
}
