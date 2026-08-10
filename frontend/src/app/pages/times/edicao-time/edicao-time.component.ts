import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin, finalize, Subject, takeUntil } from 'rxjs';
import { FormTimeComponent } from '../components/form-time/form-time.component';
import { Time } from '../../../models/time';
import { TimeService } from '../../../services/api/time.service';
import { TimeMapperService } from '../../../services/mappers/time-mapper.service';
import { OpcoesCadastroService } from '../../../services/api/opcoes-cadastro.service';
import { ListItem } from '../../../shared/components/input-list-item/input-list-item.component';
import { AlertaService } from '../../../services/alerta.service';

@Component({
  selector: 'app-edicao-time',
  imports: [CommonModule, FormTimeComponent],
  templateUrl: './edicao-time.component.html',
  styleUrl: './edicao-time.component.css'
})
export class EdicaoTimeComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  time: Time | null = null;
  opcoesTimes: ListItem[] = [];
  carregando = true;
  salvando = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private readonly timeService: TimeService,
    private readonly mapper: TimeMapperService,
    private readonly opcoesCadastroService: OpcoesCadastroService,
    private readonly alerta: AlertaService) {}

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    if (!id) {
      this.router.navigate(['/times']);
      return;
    }

    forkJoin({
      time: this.timeService.obter(id),
      times: this.opcoesCadastroService.carregarTimes()
    }).pipe(takeUntil(this.destroy$), finalize(() => this.carregando = false))
      .subscribe({
        next: ({ time, times }) => {
          this.time = this.mapper.paraModelo(time);
          this.opcoesTimes = times.filter(item => item.id !== this.time?.id);
        },
        error: error => {
          this.alerta.exibirErroHttp(error);
          this.router.navigate(['/times']);
        }
      });
  }

  salvar(time: Time) {
    if (!this.time?.id) return;
    this.salvando = true;
    this.timeService.atualizar(this.time.id, this.mapper.paraRequest(time))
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
