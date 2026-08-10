import { Component, OnDestroy, OnInit } from '@angular/core';
import { TabelaDinamicaComponent } from "../../shared/components/tabela-dinamica/tabela-dinamica.component";
import { IColunaTabela } from "../../shared/components/tabela-dinamica/tabela-dinamica.component";
import { Time } from '../../models/time';
import { Loja } from '../../models/loja';
import { Router } from '@angular/router';
import { CounterComponent } from '../../shared/components/dashboard/counter/counter.component';
import { LojaTableService } from '../../services/tables/loja-table.service';
import { TimeService } from '../../services/api/time.service';
import { finalize, Subject, takeUntil } from 'rxjs';
import { TimeMapperService } from '../../services/mappers/time-mapper.service';
import { PaginaMapperService } from '../../services/mappers/pagina-mapper.service';
import { TimeTableService } from '../../services/tables/time-table.service';
import { LojaService } from '../../services/api/loja.service';
import { LojaMapperService } from '../../services/mappers/loja-mapper.service';
import { DashboardService } from '../../services/api/dashboard.service';
import { AlertaService } from '../../services/alerta.service';

@Component({
  selector: 'home-page',
  imports: [TabelaDinamicaComponent, CounterComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  camposLojas: IColunaTabela[] = [];
  camposTimes: IColunaTabela[] = [];
  carregando = false;
  times : Time[] = []; 
  lojas : Loja[] = []; 
  quantidadeLojas: number = 0;
  quantidadeTimes: number = 0;
  
  constructor(private readonly router: Router,
              private readonly lojaTableService: LojaTableService,
              private readonly timeTableService: TimeTableService,
              private readonly timeService: TimeService,
              private readonly lojaService: LojaService,
              private readonly dashboardService: DashboardService,
              private readonly mapperTime: TimeMapperService,
              private readonly mapperLoja: LojaMapperService,
              private readonly mapperPagina: PaginaMapperService,
              private readonly alerta: AlertaService){
  }
  
  ngOnInit(): void {
    this.carregarDashboard();
  }

  private carregarTimes() {
    this.camposTimes = this.timeTableService.criarColunasTabelaResumida();
    this.timeService.consultar(1, 5)
      .pipe(takeUntil(this.destroy$), finalize(() => this.carregando = false))
      .subscribe({
        next: (dadosPaginaTimes) => {
          this.times = this.mapperPagina.paraModelos(dadosPaginaTimes, this.mapperTime.paraModelos);
        },
        error: error => this.alerta.exibirErroHttp(error)
      });
  }

  private carregarLojas() {
    this.camposLojas = this.lojaTableService.criarColunasTabelaResumida();
    this.lojaService.consultar(1, 5)
      .pipe(takeUntil(this.destroy$), finalize(() => this.carregando = false))
      .subscribe({
        next: (dadosPaginaLojas) => {
          this.lojas = this.mapperPagina.paraModelos(dadosPaginaLojas, this.mapperLoja.paraModelos);
        },
        error: error => this.alerta.exibirErroHttp(error)
      });
  }

  private carregarQuantidadeLojas(){
    this.dashboardService.obterQuantidadeLojas()
          .pipe(takeUntil(this.destroy$), finalize(() => this.carregando = false))
          .subscribe({
            next: (dadosQuantidadeLojas) => {
              this.quantidadeLojas = dadosQuantidadeLojas as number;
            },
            error: error => this.alerta.exibirErroHttp(error)
          });
  }

  private carregarQuantidadeTimes(){
    this.dashboardService.obterQuantidadeTimes()
          .pipe(takeUntil(this.destroy$), finalize(() => this.carregando = false))
          .subscribe({
            next: (dadosQuantidadeTimes) => {
              this.quantidadeTimes = dadosQuantidadeTimes as number;
            },
            error: error => this.alerta.exibirErroHttp(error)
          });
  }

  private carregarDashboard(){
    // Revisar loadings por dash (this carregando)    
    this.carregando = true;
    this.carregarTimes();
    this.carregarLojas();
    this.carregarQuantidadeLojas();
    this.carregarQuantidadeTimes();
  }

  // Eventos  
  adicionarTime() {
    this.router.navigate(['/times/novo-time']);
  }
    
  editarTime(time: Time) {
    this.router.navigate([`/times/${time.id}` ]);
  }
  
  removerTime(time: Time) {
    if (!confirm(`Deseja realmente excluir o time ${time.nome}?`)) return;
    this.timeService.deletar(time.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.alerta.exibirSucesso(`Time "${time.nome}" excluído com sucesso.`);
          this.carregarTimes();
        },
        error: error => this.alerta.exibirErroHttp(error)
      });
  }
  adicionarLoja() {
    this.router.navigate(['/lojas/nova-loja']);
  }
  
  editarLoja(loja: Loja) {
    this.router.navigate([`/lojas/${loja.id}` ]);
  }
  
  removerLoja(loja: Loja) {
    if (!confirm(`Deseja realmente excluir a loja ${loja.nome}?`)) return;
    this.lojaService.deletar(loja.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.alerta.exibirSucesso(`Loja "${loja.nome}" excluída com sucesso.`);
          this.carregarLojas();
        },
        error: error => this.alerta.exibirErroHttp(error)
      });
  }
    
  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
