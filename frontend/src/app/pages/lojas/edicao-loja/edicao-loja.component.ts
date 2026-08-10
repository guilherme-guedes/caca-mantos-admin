import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin, finalize, Subject, takeUntil } from 'rxjs';
import { FormLojaComponent } from '../components/form-loja/form-loja.component';
import { Loja } from '../../../models/loja';
import { LojaService } from '../../../services/api/loja.service';
import { LojaMapperService } from '../../../services/mappers/loja-mapper.service';
import { OpcoesCadastroService } from '../../../services/api/opcoes-cadastro.service';
import { ListItem } from '../../../shared/components/input-list-item/input-list-item.component';
import { AlertaService } from '../../../services/alerta.service';

@Component({
  selector: 'app-edicao-loja',
  imports: [CommonModule, FormLojaComponent],
  templateUrl: './edicao-loja.component.html',
  styleUrl: './edicao-loja.component.css'
})
export class EdicaoLojaComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  loja: Loja | null = null;
  opcoesTimes: ListItem[] = [];
  opcoesTemplates: ListItem[] = [];
  carregando = true;
  salvando = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private readonly lojaService: LojaService,
    private readonly mapper: LojaMapperService,
    private readonly opcoesCadastroService: OpcoesCadastroService,
    private readonly alerta: AlertaService) {}

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    if (!id) {
      this.router.navigate(['/lojas']);
      return;
    }

    forkJoin({
      loja: this.lojaService.obter(id),
      times: this.opcoesCadastroService.carregarTimes(),
      templates: this.opcoesCadastroService.carregarTemplates()
    }).pipe(takeUntil(this.destroy$), finalize(() => this.carregando = false))
      .subscribe({
        next: ({ loja, times, templates }) => {
          this.loja = this.mapper.paraModelo(loja);
          this.opcoesTimes = times;
          this.opcoesTemplates = templates;
        },
        error: error => {
          this.alerta.exibirErroHttp(error);
          this.router.navigate(['/lojas']);
        }
      });
  }

  salvar(loja: Loja) {
    if (!this.loja?.id) return;
    this.salvando = true;
    this.lojaService.atualizar(this.loja.id, this.mapper.paraRequest(loja))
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
