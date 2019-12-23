import axios from 'axios';

const API_URL = process.env.VUE_APP_API_URL || 'http://localhost:5000/api';

/**
 * Invoice service for API interactions
 */
class InvoiceService {
  constructor() {
    this.client = axios.create({
      baseURL: API_URL,
      headers: {
        'Content-Type': 'application/json'
      }
    });

    // Add request interceptor for authentication
    this.client.interceptors.request.use(
      config => {
        const token = localStorage.getItem('token');
        if (token) {
          config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
      },
      error => Promise.reject(error)
    );
  }

  /**
   * Gets all invoices with optional filters
   */
  async getInvoices(filters = {}) {
    const response = await this.client.get('/invoices', { params: filters });
    return response.data;
  }

  /**
   * Gets a single invoice by ID
   */
  async getInvoiceById(id) {
    const response = await this.client.get(`/invoices/${id}`);
    return response.data;
  }

  /**
   * Creates a new invoice
   */
  async createInvoice(invoiceData) {
    const response = await this.client.post('/invoices', invoiceData);
    return response.data;
  }

  /**
   * Updates an existing invoice
   */
  async updateInvoice(id, invoiceData) {
    const response = await this.client.put(`/invoices/${id}`, invoiceData);
    return response.data;
  }

  /**
   * Deletes an invoice
   */
  async deleteInvoice(id) {
    await this.client.delete(`/invoices/${id}`);
  }

  /**
   * Generates PDF for an invoice
   */
  async generatePDF(invoiceId) {
    const response = await this.client.get(`/invoices/${invoiceId}/pdf`, {
      responseType: 'blob'
    });
    return response.data;
  }

  /**
   * Sends invoice via email
   */
  async sendInvoiceEmail(invoiceId, emailData) {
    const response = await this.client.post(`/invoices/${invoiceId}/send`, emailData);
    return response.data;
  }

  /**
   * Gets invoice statistics
   */
  async getStatistics() {
    const response = await this.client.get('/invoices/statistics');
    return response.data;
  }

  /**
   * Duplicates an existing invoice
   */
  async duplicateInvoice(invoiceId) {
    const response = await this.client.post(`/invoices/${invoiceId}/duplicate`);
    return response.data;
  }

  /**
   * Marks invoice as paid
   */
  async markAsPaid(invoiceId, paymentData) {
    const response = await this.client.post(`/invoices/${invoiceId}/mark-paid`, paymentData);
    return response.data;
  }

  /**
   * Gets aging report
   */
  async getAgingReport() {
    const response = await this.client.get('/invoices/aging-report');
    return response.data;
  }

  /**
   * Exports invoices to Excel
   */
  async exportToExcel(filters = {}) {
    const response = await this.client.get('/invoices/export/excel', {
      params: filters,
      responseType: 'blob'
    });
    return response.data;
  }

  /**
   * Creates a recurring billing subscription
   */
  async createSubscription(subscriptionData) {
    const response = await this.client.post('/subscriptions', subscriptionData);
    return response.data;
  }

  /**
   * Gets all subscriptions
   */
  async getSubscriptions() {
    const response = await this.client.get('/subscriptions');
    return response.data;
  }

  /**
   * Updates subscription
   */
  async updateSubscription(id, subscriptionData) {
    const response = await this.client.put(`/subscriptions/${id}`, subscriptionData);
    return response.data;
  }

  /**
   * Cancels a subscription
   */
  async cancelSubscription(id) {
    await this.client.delete(`/subscriptions/${id}`);
  }
}

export default new InvoiceService();
