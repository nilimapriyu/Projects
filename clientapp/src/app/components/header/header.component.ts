import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BotStatus, TradingMode } from '../../core/models/trading.models';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent {
  @Input() status?: BotStatus;
  @Input() isConnected: boolean = false;
  @Input() isDarkMode: boolean = true;

  @Output() toggleBot = new EventEmitter<void>();
  @Output() toggleMode = new EventEmitter<TradingMode>();
  @Output() squareOffAll = new EventEmitter<void>();
  @Output() openSettings = new EventEmitter<void>();
  @Output() themeChange = new EventEmitter<boolean>();
  @Output() openAiCopilot = new EventEmitter<void>();
  @Output() openDocs = new EventEmitter<void>();

  TradingMode = TradingMode;

  onToggleBot(): void {
    this.toggleBot.emit();
  }

  onToggleMode(mode: TradingMode): void {
    this.toggleMode.emit(mode);
  }

  onSquareOffAll(): void {
    this.squareOffAll.emit();
  }

  onOpenSettings(): void {
    this.openSettings.emit();
  }

  onOpenAiCopilot(): void {
    this.openAiCopilot.emit();
  }

  onOpenDocs(): void {
    this.openDocs.emit();
  }

  toggleTheme(): void {
    this.themeChange.emit(!this.isDarkMode);
  }
}
