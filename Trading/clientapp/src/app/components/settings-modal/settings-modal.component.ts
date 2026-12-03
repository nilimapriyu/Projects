import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BotConfig, TradingMode } from '../../core/models/trading.models';

@Component({
  selector: 'app-settings-modal',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './settings-modal.component.html',
  styleUrls: ['./settings-modal.component.css']
})
export class SettingsModalComponent {
  @Input() config!: BotConfig;
  @Output() close = new EventEmitter<void>();
  @Output() save = new EventEmitter<Partial<BotConfig>>();

  TradingMode = TradingMode;

  setCapitalPreset(amount: number): void {
    if (this.config) {
      this.config.maxTotalCapitalLimit = amount;
    }
  }

  onSave(): void {
    this.save.emit(this.config);
  }

  onClose(): void {
    this.close.emit();
  }
}
