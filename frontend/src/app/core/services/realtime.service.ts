import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { environment } from '../../../environments/environment';

/// <summary>Additive real-time push — a connection is a convenience, never a requirement.
/// Every event just tells a screen "go re-fetch"; state always resolves via the matching REST call.</summary>
@Injectable({ providedIn: 'root' })
export class RealtimeService {
  private connection: signalR.HubConnection | null = null;
  private connectPromise: Promise<void> | null = null;

  private ensureConnected(): Promise<void> {
    if (this.connection && this.connection.state === signalR.HubConnectionState.Connected) {
      return Promise.resolve();
    }
    if (this.connectPromise) {
      return this.connectPromise;
    }

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(environment.hubUrl)
      .withAutomaticReconnect()
      .build();

    this.connectPromise = this.connection
      .start()
      .catch(() => {
        // No live push this session — polling already keeps every screen eventually consistent.
      })
      .finally(() => {
        this.connectPromise = null;
      });

    return this.connectPromise;
  }

  async joinBranch(branchId: string): Promise<void> {
    await this.ensureConnected();
    await this.connection?.invoke('JoinBranch', branchId).catch(() => undefined);
  }

  async joinTable(tableId: string): Promise<void> {
    await this.ensureConnected();
    await this.connection?.invoke('JoinTable', tableId).catch(() => undefined);
  }

  async joinStation(stationId: string): Promise<void> {
    await this.ensureConnected();
    await this.connection?.invoke('JoinStation', stationId).catch(() => undefined);
  }

  on(eventName: string, callback: (...args: unknown[]) => void): void {
    this.ensureConnected().then(() => this.connection?.on(eventName, callback));
  }

  off(eventName: string, callback: (...args: unknown[]) => void): void {
    this.connection?.off(eventName, callback);
  }
}
