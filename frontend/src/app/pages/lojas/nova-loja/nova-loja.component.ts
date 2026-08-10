import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { forkJoin, finalize, Subject, takeUntil } from 'rxjs';
import { FormLojaComponent } from '../components/form-loja/form-loja.component';
import { Loja } from '../../../models/loja';
import { LojaService } from '../../../services/api/loja.service';
import { LojaMapperService } from '../../../services/mappers/loja-mapper.service';
import { OpcoesCadastroService } from '../../../services/api/opcoes-cadastro.service';
import { ListItem } from '../../../shared/components/input-list-item/input-list-item.component';
import { AlertaService } from '../../../services/alerta.service';

@Component({
  selector: 'app-nova-loja',
  imports: [CommonModule, FormLojaComponent],
  templateUrl: './nova-loja.component.html',
  styleUrl: './nova-loja.component.css'
})
export class NovaLojaComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  opcoesTimes: ListItem[] = [];
  opcoesTemplates: ListItem[] = [];
  carregando = true;
  salvando = false;

  constructor(
    private readonly router: Router,
    private readonly lojaService: LojaService,
    private readonly mapper: LojaMapperService,
    private readonly opcoesCadastroService: OpcoesCadastroService,
    private readonly alerta: AlertaService) {}

  ngOnInit(): void {
    forkJoin({
      times: this.opcoesCadastroService.carregarTimes(),
      templates: this.opcoesCadastroService.carregarTemplates()
    }).pipe(takeUntil(this.destroy$), finalize(() => this.carregando = false))
      .subscribe({
        next: ({ times, templates }) => {
          this.opcoesTimes = times;
          this.opcoesTemplates = templates;
        },
        error: error => this.alerta.exibirErroHttp(error)
      });
  }

  salvar(loja: Loja) {
    this.salvando = true;
    this.lojaService.criar(this.mapper.paraRequest(loja))
      .pipe(takeUntil(this.destroy$), finalize(() => this.salvando = false))
      .subscribe({
        next: () => this.router.navigate(['/lojas']),
        error: error => this.alerta.exibirErroHttp(error)
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
