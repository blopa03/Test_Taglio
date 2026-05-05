import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { ProfileService } from '../service/profileService';
import { Point } from '../model/profile.model';
import {
  AfterViewInit,
  OnInit,
  Component,
  ElementRef,
  ViewChild,
} from '@angular/core';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CommonModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
})
export class AppComponent implements OnInit, AfterViewInit {
  title = 'TestTaglio';
  profile: any;
  @ViewChild('canvas', { static: false })
  canvasRef!: ElementRef<HTMLCanvasElement>;
  constructor(private readonly profileService: ProfileService) {}

  ngOnInit(): void {
    this.profileService.get().subscribe((response) => {
      this.profile = response;
      console.log('API response:', JSON.stringify(response));
      this.draw();
    });
  }
  ngAfterViewInit(): void {
    this.draw();
  }

  draw(): void {
    if (!this.canvasRef) return;
    const canvas = this.canvasRef.nativeElement;
    const ctx = canvas.getContext('2d');

    if (
      !ctx ||
      !this.profile ||
      !this.profile.Outline ||
      !this.profile.Outline.Points ||
      this.profile.Outline.Points.length === 0
    )
      return;

    // limpiar
    ctx.clearRect(0, 0, canvas.width, canvas.height);    
    const scale = 0.2;
    const offsetX = 50;
    const offsetY = 50;

    ctx.beginPath();

    this.profile.Outline.Points.forEach((p: Point, index: number) => {
      const x = p.X * scale + offsetX;
      const y = p.Y * scale + offsetY;

      if (index === 0) {
        ctx.moveTo(x, y);
      } else {
        ctx.lineTo(x, y);
      }      
      ctx.fillStyle = 'orange';
      ctx.fillRect(x - 2, y - 2, 4, 4);
    });

    ctx.strokeStyle = 'blue';
    ctx.lineWidth = 2;
    ctx.stroke();
  }
}
