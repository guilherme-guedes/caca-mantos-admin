import { Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { TimeService } from './time.service';
import { TemplateService } from './template.service';
import { ListItem } from '../../shared/components/input-list-item/input-list-item.component';
import { PaginaMapperService } from '../mappers/pagina-mapper.service';
import { TimeMapperService } from '../mappers/time-mapper.service';
import { TemplateMapperService } from '../mappers/template-mapper.service';

@Injectable({
  providedIn: 'root'
})
export class OpcoesCadastroService {
  private readonly tamanhoPagina = 500;

  constructor(
    private readonly timeService: TimeService,
    private readonly templateService: TemplateService,
    private readonly paginaMapper: PaginaMapperService,
    private readonly timeMapper: TimeMapperService,
    private readonly templateMapper: TemplateMapperService) {}

  carregarTimes(): Observable<ListItem[]> {
    return this.timeService.consultar(1, this.tamanhoPagina).pipe(
      map(dados => this.paginaMapper.paraModelosPaginados(dados, this.timeMapper.paraModelos).itens
        .map(time => ({ id: time.id, name: `${time.nome} (${time.identificador})` })))
    );
  }

  carregarTemplates(): Observable<ListItem[]> {
    return this.templateService.consultar(1, this.tamanhoPagina).pipe(
      map(dados => this.paginaMapper.paraModelosPaginados(dados, this.templateMapper.paraModelos).itens
        .map(template => ({ id: template.id, name: template.nome })))
    );
  }
}
