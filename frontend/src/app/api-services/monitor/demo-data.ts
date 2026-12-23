import { Device } from './monitor-api.models';

// Probni prekidači mijenjaju samo ove objekte u memoriji.
export class DemoData {
  private now = Date.now();
  private ago = (minutes: number) => new Date(this.now - minutes * 60000).toISOString();
  devices: Device[] = [
    {
      id: 1,
      name: 'Noćno svjetlo',
      type: 'Light',
      isOn: true,
      isEnabled: true,
      lastUpdatedAt: this.ago(8),
    },
    {
      id: 2,
      name: 'Ventilator',
      type: 'Fan',
      isOn: false,
      isEnabled: true,
      lastUpdatedAt: this.ago(15),
    },
    {
      id: 3,
      name: 'Zvučni signal',
      type: 'Buzzer',
      isOn: false,
      isEnabled: true,
      lastUpdatedAt: this.ago(23),
    },
  ];
}
