import * as signalR from '@microsoft/signalr'
import type { InventoryNotification } from '../types'

let connection: signalR.HubConnection | null = null

export function startSignalR(onInventoryChanged: (data: InventoryNotification) => void) {
  const token = localStorage.getItem('wms_token')
  if (!token) return

  connection = new signalR.HubConnectionBuilder()
    .withUrl(`/hubs/wms?access_token=${token}`)
    .withAutomaticReconnect()
    .build()

  connection.on('InventoryChanged', onInventoryChanged)

  connection
    .start()
    .catch((err) => console.warn('SignalR connection failed:', err))
}

export function stopSignalR() {
  connection?.stop()
  connection = null
}
