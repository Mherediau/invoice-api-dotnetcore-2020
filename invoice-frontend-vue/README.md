# Invoice Management System - Vue.js 2.6 Frontend

## Overview

Modern Single Page Application built with Vue.js 2.6 for invoice management. Features include invoice creation, recurring billing, payment tracking, PDF generation, and multi-tenant support with real-time updates.

## Technology Stack

| Technology          | Version | Purpose                             |
| ------------------- | ------- | ----------------------------------- |
| **Vue.js**          | 2.6.11  | Progressive JavaScript framework    |
| **Vue Router**      | 3.2.0   | Official router for Vue.js          |
| **Vuex**            | 3.4.0   | State management pattern + library  |
| **Vue CLI**         | 4.4.0   | Standard tooling for Vue.js         |
| **Vuetify**         | 2.3.0   | Material Design component framework |
| **Axios**           | 0.19.2  | Promise-based HTTP client           |
| **Vue-Chartjs**     | 3.5.1   | Chart.js wrapper for Vue            |
| **VeeValidate**     | 3.3.0   | Form validation library             |
| **Vue-PDF**         | 4.2.0   | PDF viewer component                |
| **Vue-Moment**      | 4.1.0   | Date/time handling                  |
| **Vue2-Datepicker** | 3.8.0   | Date picker component               |
| **Vue-Toasted**     | 1.1.28  | Toast notifications                 |
| **Webpack**         | 4.43.0  | Module bundler                      |
| **Babel**           | 7.10.0  | JavaScript compiler                 |
| **ESLint**          | 6.8.0   | Code linting                        |
| **Jest**            | 26.1.0  | Testing framework                   |
| **Vue Test Utils**  | 1.0.3   | Component testing utilities         |

## Features

### 1. Invoice Management

- Create, edit, and delete invoices
- Line item management with pricing
- Tax calculations (multiple tax rates)
- Discount application
- Invoice templates
- Batch invoice generation
- Invoice duplication

### 2. Customer Management

- Customer directory with search
- Customer payment history
- Outstanding balance tracking
- Customer notes and tags
- Contact management
- Credit limit monitoring

### 3. Payment Tracking

- Payment recording
- Multiple payment methods (Credit Card, ACH, Check, Cash)
- Partial payment support
- Payment reminders
- Payment history timeline
- Refund processing

### 4. Recurring Billing

- Subscription management
- Automated invoice generation
- Flexible billing cycles (monthly, quarterly, yearly)
- Prorated billing
- Trial periods
- Auto-payment setup

### 5. Reporting & Analytics

- Revenue dashboard
- Aging reports (30/60/90 days)
- Payment trends
- Customer analytics
- Tax reports
- Export to Excel/PDF

### 6. PDF Generation

- Customizable invoice templates
- Logo and branding
- Multi-language support
- Email delivery
- Bulk PDF generation

## Project Structure

```
invoice-frontend-vue/
├── public/
│   ├── index.html
│   ├── favicon.ico
│   └── assets/
├── src/
│   ├── assets/
│   │   ├── images/
│   │   ├── styles/
│   │   │   ├── variables.scss
│   │   │   ├── mixins.scss
│   │   │   └── global.scss
│   │   └── templates/
│   ├── components/
│   │   ├── common/
│   │   │   ├── AppBar.vue
│   │   │   ├── Drawer.vue
│   │   │   ├── DataTable.vue
│   │   │   ├── ConfirmDialog.vue
│   │   │   └── LoadingOverlay.vue
│   │   ├── invoice/
│   │   │   ├── InvoiceList.vue
│   │   │   ├── InvoiceForm.vue
│   │   │   ├── InvoiceLineItems.vue
│   │   │   ├── InvoicePreview.vue
│   │   │   └── InvoiceStatusChip.vue
│   │   ├── customer/
│   │   │   ├── CustomerList.vue
│   │   │   ├── CustomerForm.vue
│   │   │   └── CustomerCard.vue
│   │   ├── payment/
│   │   │   ├── PaymentForm.vue
│   │   │   ├── PaymentHistory.vue
│   │   │   └── PaymentMethodSelector.vue
│   │   └── recurring/
│   │       ├── SubscriptionList.vue
│   │       ├── SubscriptionForm.vue
│   │       └── BillingCycleSelector.vue
│   ├── views/
│   │   ├── Dashboard.vue
│   │   ├── Invoices.vue
│   │   ├── InvoiceDetails.vue
│   │   ├── Customers.vue
│   │   ├── Payments.vue
│   │   ├── RecurringBilling.vue
│   │   ├── Reports.vue
│   │   └── Settings.vue
│   ├── store/
│   │   ├── index.js
│   │   ├── modules/
│   │   │   ├── auth.js
│   │   │   ├── invoices.js
│   │   │   ├── customers.js
│   │   │   ├── payments.js
│   │   │   └── subscriptions.js
│   │   └── plugins/
│   ├── router/
│   │   ├── index.js
│   │   └── guards.js
│   ├── services/
│   │   ├── api.js
│   │   ├── authService.js
│   │   ├── invoiceService.js
│   │   ├── customerService.js
│   │   └── paymentService.js
│   ├── utils/
│   │   ├── formatters.js
│   │   ├── validators.js
│   │   ├── constants.js
│   │   └── helpers.js
│   ├── mixins/
│   │   ├── formValidation.js
│   │   └── dateFormatting.js
│   ├── directives/
│   │   └── currency.js
│   ├── filters/
│   │   ├── currency.js
│   │   └── date.js
│   ├── plugins/
│   │   ├── vuetify.js
│   │   └── veevalidate.js
│   ├── App.vue
│   └── main.js
├── tests/
│   ├── unit/
│   └── e2e/
├── .env.development
├── .env.production
├── vue.config.js
├── babel.config.js
├── package.json
└── README.md
```

## Key Components

### Invoice List Component

```vue
<template>
  <v-container fluid>
    <v-card>
      <v-card-title>
        <v-text-field
          v-model="search"
          append-icon="mdi-magnify"
          label="Search invoices"
          single-line
          hide-details
        ></v-text-field>
        <v-spacer></v-spacer>
        <v-btn color="primary" @click="createInvoice">
          <v-icon left>mdi-plus</v-icon>
          New Invoice
        </v-btn>
      </v-card-title>

      <v-data-table
        :headers="headers"
        :items="invoices"
        :search="search"
        :loading="loading"
        class="elevation-1"
      >
        <template v-slot:item.status="{ item }">
          <invoice-status-chip :status="item.status" />
        </template>

        <template v-slot:item.totalAmount="{ item }">
          {{ item.totalAmount | currency }}
        </template>

        <template v-slot:item.dueDate="{ item }">
          {{ item.dueDate | moment("MM/DD/YYYY") }}
        </template>

        <template v-slot:item.actions="{ item }">
          <v-icon small class="mr-2" @click="viewInvoice(item.id)">
            mdi-eye
          </v-icon>
          <v-icon small class="mr-2" @click="editInvoice(item.id)">
            mdi-pencil
          </v-icon>
          <v-icon small @click="deleteInvoice(item.id)"> mdi-delete </v-icon>
        </template>
      </v-data-table>
    </v-card>
  </v-container>
</template>

<script>
import { mapState, mapActions } from "vuex";
import InvoiceStatusChip from "@/components/invoice/InvoiceStatusChip.vue";

export default {
  name: "InvoiceList",

  components: {
    InvoiceStatusChip,
  },

  data() {
    return {
      search: "",
      headers: [
        { text: "Invoice #", value: "invoiceNumber" },
        { text: "Customer", value: "customerName" },
        { text: "Date", value: "invoiceDate" },
        { text: "Due Date", value: "dueDate" },
        { text: "Amount", value: "totalAmount" },
        { text: "Status", value: "status" },
        { text: "Actions", value: "actions", sortable: false },
      ],
    };
  },

  computed: {
    ...mapState("invoices", ["invoices", "loading"]),
  },

  methods: {
    ...mapActions("invoices", ["fetchInvoices", "removeInvoice"]),

    createInvoice() {
      this.$router.push({ name: "invoice-create" });
    },

    viewInvoice(id) {
      this.$router.push({ name: "invoice-details", params: { id } });
    },

    editInvoice(id) {
      this.$router.push({ name: "invoice-edit", params: { id } });
    },

    async deleteInvoice(id) {
      const confirmed = await this.$confirm("Delete this invoice?", {
        title: "Confirm Delete",
        buttonTrueText: "Delete",
        buttonFalseText: "Cancel",
      });

      if (confirmed) {
        await this.removeInvoice(id);
        this.$toast.success("Invoice deleted successfully");
      }
    },
  },

  mounted() {
    this.fetchInvoices();
  },
};
</script>
```

### Vuex Store (Invoices Module)

```javascript
import invoiceService from "@/services/invoiceService";

const state = {
  invoices: [],
  currentInvoice: null,
  loading: false,
  error: null,
};

const getters = {
  getInvoiceById: (state) => (id) => {
    return state.invoices.find((invoice) => invoice.id === id);
  },

  overdueInvoices: (state) => {
    const today = new Date();
    return state.invoices.filter(
      (invoice) =>
        new Date(invoice.dueDate) < today && invoice.status !== "PAID"
    );
  },

  totalRevenue: (state) => {
    return state.invoices
      .filter((invoice) => invoice.status === "PAID")
      .reduce((sum, invoice) => sum + invoice.totalAmount, 0);
  },
};

const mutations = {
  SET_INVOICES(state, invoices) {
    state.invoices = invoices;
  },

  SET_CURRENT_INVOICE(state, invoice) {
    state.currentInvoice = invoice;
  },

  ADD_INVOICE(state, invoice) {
    state.invoices.push(invoice);
  },

  UPDATE_INVOICE(state, updatedInvoice) {
    const index = state.invoices.findIndex(
      (inv) => inv.id === updatedInvoice.id
    );
    if (index !== -1) {
      state.invoices.splice(index, 1, updatedInvoice);
    }
  },

  REMOVE_INVOICE(state, invoiceId) {
    state.invoices = state.invoices.filter((inv) => inv.id !== invoiceId);
  },

  SET_LOADING(state, loading) {
    state.loading = loading;
  },

  SET_ERROR(state, error) {
    state.error = error;
  },
};

const actions = {
  async fetchInvoices({ commit }, filters = {}) {
    commit("SET_LOADING", true);
    commit("SET_ERROR", null);

    try {
      const invoices = await invoiceService.getInvoices(filters);
      commit("SET_INVOICES", invoices);
    } catch (error) {
      commit("SET_ERROR", error.message);
      throw error;
    } finally {
      commit("SET_LOADING", false);
    }
  },

  async fetchInvoiceById({ commit }, id) {
    commit("SET_LOADING", true);
    commit("SET_ERROR", null);

    try {
      const invoice = await invoiceService.getInvoiceById(id);
      commit("SET_CURRENT_INVOICE", invoice);
      return invoice;
    } catch (error) {
      commit("SET_ERROR", error.message);
      throw error;
    } finally {
      commit("SET_LOADING", false);
    }
  },

  async createInvoice({ commit }, invoiceData) {
    commit("SET_LOADING", true);
    commit("SET_ERROR", null);

    try {
      const invoice = await invoiceService.createInvoice(invoiceData);
      commit("ADD_INVOICE", invoice);
      return invoice;
    } catch (error) {
      commit("SET_ERROR", error.message);
      throw error;
    } finally {
      commit("SET_LOADING", false);
    }
  },

  async updateInvoice({ commit }, { id, invoiceData }) {
    commit("SET_LOADING", true);
    commit("SET_ERROR", null);

    try {
      const invoice = await invoiceService.updateInvoice(id, invoiceData);
      commit("UPDATE_INVOICE", invoice);
      return invoice;
    } catch (error) {
      commit("SET_ERROR", error.message);
      throw error;
    } finally {
      commit("SET_LOADING", false);
    }
  },

  async removeInvoice({ commit }, id) {
    commit("SET_LOADING", true);
    commit("SET_ERROR", null);

    try {
      await invoiceService.deleteInvoice(id);
      commit("REMOVE_INVOICE", id);
    } catch (error) {
      commit("SET_ERROR", error.message);
      throw error;
    } finally {
      commit("SET_LOADING", false);
    }
  },

  async generatePDF({ commit }, invoiceId) {
    commit("SET_LOADING", true);

    try {
      const pdfBlob = await invoiceService.generatePDF(invoiceId);
      return pdfBlob;
    } catch (error) {
      commit("SET_ERROR", error.message);
      throw error;
    } finally {
      commit("SET_LOADING", false);
    }
  },
};

export default {
  namespaced: true,
  state,
  getters,
  mutations,
  actions,
};
```

## Build & Deployment

### Development

```bash
# Install dependencies
npm install

# Serve with hot reload at localhost:8080
npm run serve

# Run with specific mode
npm run serve -- --mode development
```

### Production Build

```bash
# Build for production with minification
npm run build

# Output directory: dist/
```

### Docker Deployment

```dockerfile
# Build stage
FROM node:12-alpine as build-stage
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build

# Production stage
FROM nginx:stable-alpine as production-stage
COPY --from=build-stage /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

## Testing

```bash
# Run unit tests
npm run test:unit

# Run e2e tests
npm run test:e2e

# Run all tests
npm test
```

## Environment Configuration

### .env.development

```
VUE_APP_API_URL=http://localhost:5000/api
VUE_APP_TENANT_ID=dev-tenant
VUE_APP_STRIPE_PUBLIC_KEY=pk_test_...
```

### .env.production

```
VUE_APP_API_URL=https://api.invoicemgmt.company.com/api
VUE_APP_TENANT_ID=${TENANT_ID}
VUE_APP_STRIPE_PUBLIC_KEY=pk_live_...
```

## Performance Optimizations

- **Lazy Loading**: Route-level code splitting
- **Component Caching**: keep-alive for frequently accessed components
- **Virtual Scrolling**: For large data tables
- **Debouncing**: Search input optimization
- **Image Lazy Loading**: v-lazy-image directive
- **Bundle Analysis**: webpack-bundle-analyzer
- **Tree Shaking**: Unused code elimination

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## License

© 2020 Company Name. All rights reserved.
