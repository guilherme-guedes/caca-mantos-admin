import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { AlertaService } from '../../../services/alerta.service';

@Component({
  selector: 'app-alerta',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './alerta.component.html',
  styleUrl: './alerta.component.css'
})
export class AlertaComponent {
  constructor(readonly alertaService: AlertaService) {}

  fechar(): void {
    this.alertaService.fechar();
  }
}
