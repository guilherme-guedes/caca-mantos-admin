import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { finalize, Subject, takeUntil } from 'rxjs';
import { FormTimeComponent } from '../components/form-time/form-time.component';
import { Time } from '../../../models/time';
import { TimeService } from '../../../services/api/time.service';
import { TimeMapperService } from '../../../services/mappers/time-mapper.service';
import { OpcoesCadastroService } from '../../../services/api/opcoes-cadastro.service';
import { ListItem } from '../../../shared/components/input-list-item/input-list-item.component';
import { CommonModule } from '@angular/common';
import { AlertaService } from '../../../services/alerta.service';

@Component({
  selector: 'app-novo-time',
  imports: [CommonModule, FormTimeComponent],
  templateUrl: './novo-time.component.html',
  styleUrl: './novo-time.component.css'
})
export class NovoTimeComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  opcoesTimes: ListItem[] = [];
  carregando = true;
  salvando = false;

  constructor(
    private readonly router: Router,
    private readonly timeService: TimeService,
    private readonly mapper: TimeMapperService,
    private readonly opcoesCadastroService: OpcoesCadastroService,
    private readonly alerta: AlertaService) {}

  ngOnInit(): void {
    this.opcoesCadastroService.carregarTimes()
      .pipe(takeUntil(this.destroy$), finalize(() => this.carregando = false))
      .subscribe({
        next: times => this.opcoesTimes = times,
        error: error => this.alerta.exibirErroHttp(error)
      });
  }

  salvar(time: Time) {
    this.salvando = true;
    this.timeService.criar(this.mapper.paraRequest(time))
      .pipe(takeUntil(this.destroy$), finalize(() => this.salvando = false))
      .subscribe({
        next: () => this.router.navigate(['/times']),
        error: error => this.alerta.exibirErroHttp(error)
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
