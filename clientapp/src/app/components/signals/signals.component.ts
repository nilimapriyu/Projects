import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SignalType, TradingSignal } from '../../core/models/trading.models';

@Component({
  selector: 'app-signals',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './signals.component.html',
  styleUrls: ['./signals.component.css']
})
export class SignalsComponent {
  @Input() signals: TradingSignal[] = [];

  SignalType = SignalType;
}
