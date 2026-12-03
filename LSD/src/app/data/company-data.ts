import { CompanyConfig, TechStackItem, ServiceItem, CaseStudyItem, TestimonialItem, TeamMember } from '../models/company.model';

export const COMPANY_CONFIG: CompanyConfig = {
  name: 'Local to Global',
  shortName: 'LSG',
  tagline: 'Engineering Enterprise Web, Cloud & AI/ML Solutions in .NET, Python, React, Angular & Azure',
  email: 'Meet.m.dev9221@gmail.com',
  phone: '+91 63532 11906',
  address: 'Satelite Road, Mota Varachha, Surat - 394101, Gujarat, India',
  workingHours: 'Mon - Sat: 9:00 AM - 7:00 PM IST | 24/7 Production Support',
  logoSvg: `<svg width="44" height="44" viewBox="0 0 100 100" fill="none" xmlns="http://www.w3.org/2000/svg">
    <rect width="100" height="100" rx="22" fill="#0e0908" stroke="#ffbd59" stroke-width="3"/>
    <!-- Orbital Globe Rings (Local to Global) -->
    <ellipse cx="50" cy="50" rx="34" ry="18" stroke="#f6dd9e" stroke-width="2.5" stroke-dasharray="3 3" opacity="0.6"/>
    <ellipse cx="50" cy="50" rx="18" ry="34" stroke="#ffbd59" stroke-width="2.2" opacity="0.5"/>
    <circle cx="50" cy="50" r="32" stroke="#ffbd59" stroke-width="2.5"/>
    <!-- Central LSG Monogram & Ascent -->
    <path d="M34 38v24h18" stroke="#ffbd59" stroke-width="4.5" stroke-linecap="round" stroke-linejoin="round"/>
    <path d="M66 40c-2.5-3-6-4.5-10-4.5-7 0-11 5-11 11s4 11 11 11c6 0 10-3 10-8h-8" stroke="#f6dd9e" stroke-width="4.5" stroke-linecap="round" stroke-linejoin="round"/>
    <!-- Ascending Global Arrow -->
    <path d="M64 26l12 0l0 12M76 26L52 50" stroke="#ffbd59" stroke-width="3.5" stroke-linecap="round" stroke-linejoin="round"/>
  </svg>`,
  stats: {
    projectsCompleted: '35+',
    uptimeSla: '99.99%',
    seniorEngineers: '12+',
    performanceBoost: '60% Faster Load'
  },
  socialLinks: {
    github: 'https://github.com/meet-makvana',
    linkedin: 'https://linkedin.com/in/meet-makvana',
    twitter: 'https://x.com/meet_makvana_dev',
    azureMarketplace: 'https://azuremarketplace.microsoft.com'
  }
};

export const TEAM_MEMBERS: TeamMember[] = [
  {
    id: 'meet-makvana',
    name: 'Meet Makvana',
    role: 'Co-Founder & Lead Full-Stack Architect',
    qualification: 'B.Tech in Computer Engineering (UTU)',
    location: 'Surat, Gujarat, India',
    experienceYears: '3.5+ Years Enterprise Experience',
    bio: 'Specialized in taking software systems from local architecture to global scale. Deep expertise in ASP.NET Core, Angular enterprise modernizations, Azure Serverless, and HIPAA-compliant healthcare solutions.',
    primarySpecialties: ['.NET Core 8/9', 'Angular 17/18', 'Microsoft Azure', 'Microservices', 'Azure Functions', 'SQL Server'],
    keyAchievements: [
      'Accelerated enterprise application performance by 60% (reduced load times from 10m to <3m)',
      'Successfully migrated large-scale enterprise system from Angular 9 to Angular 17',
      'Engineered Optum Health physician data and document management platform',
      'Orchestrated zero-downtime Azure storage migrations across Tables, Queues, and Blobs'
    ],
    email: 'Meet.m.dev9221@gmail.com',
    phone: '+91 63532 11906',
    avatarText: 'MM'
  },
  {
    id: 'nilima-patil',
    name: 'Nilima Patil',
    role: 'Co-Founder & Principal Software Engineer',
    qualification: 'Master of Computer Management (MCM), NMU',
    location: 'Pune / Maharashtra, India',
    experienceYears: '4+ Years Enterprise Experience',
    bio: 'Expert in distributed microservices, Apache Kafka event streaming, robust ASP.NET Core & MVC architectures, enterprise reporting platforms, and high-performance frontends in Angular & React.',
    primarySpecialties: ['ASP.NET Core / MVC', 'Apache Kafka', 'Angular', 'React', 'SQL Server & Optimization', 'OAuth / RBAC'],
    keyAchievements: [
      'Engineered S&P Global Public Davos Builder reporting platform with Kafka event streaming',
      'Delivered secure healthcare analytics and physician reporting systems with Azure Application Insights',
      'Spearheaded enterprise ecommerce platform (InterConnectCRM) with automated checkout and payment gateways',
      'Identified and resolved Fortify security vulnerabilities to ensure enterprise regulatory compliance'
    ],
    email: 'nilima.patil.dev@gmail.com',
    phone: '+91 97278 98848',
    avatarText: 'NP'
  },
  {
    id: 'pallavi-kasture',
    name: 'Pallavi Kasture',
    role: 'Co-Founder & Principal AIML Engineer',
    qualification: 'B.Tech in Computer Engineering',
    location: 'Pune / Maharashtra, India',
    experienceYears: '4+ Years Enterprise Experience',
    bio: 'Data Scientist & AIML Engineer with 4+ years delivering scalable solutions across Generative AI, Agentic AI, LLM-powered RAG pipelines (LangChain, LangGraph), vector search (FAISS, Pinecone), and production Machine Learning systems.',
    primarySpecialties: ['Generative AI & LLMs', 'Agentic AI (LangGraph)', 'RAG & Vector Search', 'Python & FastAPI', 'Predictive ML & Deep Learning', 'MLOps & Docker'],
    keyAchievements: [
      'Built Intelligent Root Cause Analysis (RCA) Generative AI system for pharmaceutical manufacturing data & CAPA generation',
      'Engineered LLM-powered applications using LangChain, LangGraph, and RAG pipelines for contextual semantic search',
      'Developed real-time Pipeline Integrity Monitoring & Leak Detection System using sensor telemetry and ML models',
      'Created and optimized Machine Learning & Deep Learning models (Random Forest, XGBoost, ANN) with high ROC-AUC precision'
    ],
    email: 'pallavii.kasturee@gmail.com',
    phone: '+91 7666650879',
    avatarText: 'PK'
  }
];

export const TECH_STACK: TechStackItem[] = [
  {
    id: 'dotnet',
    name: '.NET & C#',
    category: 'backend',
    badgeColor: '#ffbd59',
    glowColor: 'rgba(255, 189, 89, 0.4)',
    tagline: 'High-Throughput Enterprise Backend & Microservices',
    description: 'We build mission-critical web APIs, distributed microservices, and high-availability enterprise services using ASP.NET Core, C#, Entity Framework Core, and clean architecture patterns.',
    keyFeatures: [
      'ASP.NET Core Web APIs & Microservices Architecture',
      'Entity Framework Core with advanced SQL query tuning',
      'Role-Based Access Control (RBAC), OAuth & JWT Authentication',
      'xUnit automated testing achieving 90%+ code coverage'
    ],
    libraries: ['C# 12', 'ASP.NET Core', 'EF Core', 'Dapper', 'MediatR', 'xUnit'],
    primarySvg: `<svg viewBox="0 0 128 128" width="56" height="56" fill="none" xmlns="http://www.w3.org/2000/svg">
      <rect width="128" height="128" rx="24" fill="#1e1614" stroke="#ffbd59" stroke-width="2.5"/>
      <path d="M28 84V44h8.2l18 24.8V44H63v40h-8l-18.4-25.2V84H28z" fill="#ffffff"/>
      <circle cx="73" cy="80" r="5" fill="#ffbd59"/>
      <path d="M83 84V44h26v7.2H91.6v9.4h15.2v7.2H91.6v9.1h17.8V84H83z" fill="#f6dd9e"/>
    </svg>`
  },
  {
    id: 'python',
    name: 'Python, AI & LLMs',
    category: 'backend',
    badgeColor: '#f6dd9e',
    glowColor: 'rgba(246, 221, 158, 0.4)',
    tagline: 'Generative AI, LangGraph Agents & FastAPI Services',
    description: 'Led by Pallavi Kasture, we develop LLM-powered RAG pipelines, Agentic AI multi-step reasoning workflows, vector databases (Pinecone/FAISS), and high-speed asynchronous FastAPI services.',
    keyFeatures: [
      'Generative AI & Agentic AI workflows with LangChain & LangGraph',
      'RAG semantic search with vector embeddings (Pinecone, FAISS)',
      'FastAPI asynchronous APIs & microservices with Docker containerization',
      'Predictive ML pipelines with Scikit-learn, XGBoost & TensorFlow'
    ],
    libraries: ['Python 3.12', 'FastAPI', 'LangChain', 'LangGraph', 'PyTorch', 'FAISS', 'Pinecone'],
    primarySvg: `<svg viewBox="0 0 128 128" width="56" height="56" fill="none" xmlns="http://www.w3.org/2000/svg">
      <rect width="128" height="128" rx="24" fill="#1e1614" stroke="#ffbd59" stroke-width="2.5"/>
      <path d="M63.6 20c-23.7 0-22.2 10.3-22.2 10.3l.03 10.7h22.6v3.2H32.8C22.2 44.2 22 55 22 55s-.3 12.8 0 19.3c.4 8.7 6.2 12.5 12.5 12.5h7.5v-10.8c0-7.8 6.7-14.7 14.7-14.7h22.7c6.5 0 11.8-5.5 11.8-12.2V32.2c0-8.2-7.2-12.2-17.6-12.2zm-12.2 6.8a3.6 3.6 0 1 1 0 7.2 3.6 3.6 0 0 1 0-7.2z" fill="#ffbd59"/>
      <path d="M64.4 108c23.7 0 22.2-10.3 22.2-10.3l-.03-10.7H64v-3.2h31.2c10.6 0 10.8-10.8 10.8-10.8s.3-12.8 0-19.3c-.4-8.7-6.2-12.5-12.5-12.5H86v10.8c0 7.8-6.7 14.7-14.7 14.7H48.6c-6.5 0-11.8 5.5-11.8 12.2v16.9c0 8.2 7.2 12.2 17.6 12.2zm12.2-6.8a3.6 3.6 0 1 1 0-7.2 3.6 3.6 0 0 1 0 7.2z" fill="#f6dd9e"/>
    </svg>`
  },
  {
    id: 'react',
    name: 'React & Next.js',
    category: 'frontend',
    badgeColor: '#ffbd59',
    glowColor: 'rgba(255, 189, 89, 0.4)',
    tagline: 'High-Conversion Web Applications & Interactive Portals',
    description: 'We build responsive, modern web interfaces and component libraries with React, Next.js, and TypeScript, optimized for high Core Web Vitals and seamless user experiences.',
    keyFeatures: [
      'Next.js Server Side Rendering (SSR) & Static Generation',
      'Dynamic state management with Redux Toolkit & React Query',
      'Tailwind CSS design systems and accessible UI components',
      'Interactive dashboards for analytics, e-commerce and SaaS'
    ],
    libraries: ['React 18/19', 'Next.js', 'TypeScript', 'TailwindCSS', 'TanStack Query'],
    primarySvg: `<svg viewBox="0 0 128 128" width="56" height="56" fill="none" xmlns="http://www.w3.org/2000/svg">
      <rect width="128" height="128" rx="24" fill="#1e1614" stroke="#ffbd59" stroke-width="2.5"/>
      <ellipse cx="64" cy="64" rx="11" ry="11" fill="#ffbd59"/>
      <g stroke="#f6dd9e" stroke-width="4.5" fill="none">
        <ellipse cx="64" cy="64" rx="42" ry="16"/>
        <ellipse cx="64" cy="64" rx="42" ry="16" transform="rotate(60 64 64)"/>
        <ellipse cx="64" cy="64" rx="42" ry="16" transform="rotate(120 64 64)"/>
      </g>
    </svg>`
  },
  {
    id: 'angular',
    name: 'Angular Enterprise',
    category: 'frontend',
    badgeColor: '#f6dd9e',
    glowColor: 'rgba(246, 221, 158, 0.4)',
    tagline: 'Robust Enterprise Single Page Applications & Portals',
    description: 'Specialists in enterprise Angular architecture with proven real-world migrations (Angular 9 to Angular 17/18), Standalone Components, reactive Signals, and RxJS data streams.',
    keyFeatures: [
      'Modern Standalone Components, Inputs & Outputs',
      'Angular Signals & reactive form validation',
      'Enterprise application migration & performance tuning',
      'Modular dashboard development and reusable template systems'
    ],
    libraries: ['Angular 18+', 'TypeScript', 'RxJS', 'NgRx', 'Angular Material', 'Tailwind'],
    primarySvg: `<svg viewBox="0 0 128 128" width="56" height="56" fill="none" xmlns="http://www.w3.org/2000/svg">
      <rect width="128" height="128" rx="24" fill="#1e1614" stroke="#ffbd59" stroke-width="2.5"/>
      <path d="M64 18L24 32l6.2 52.8L64 110l33.8-25.2L104 32 64 18z" fill="#ffbd59"/>
      <path d="M64 18v92l33.8-25.2L104 32 64 18z" fill="#e5a94d"/>
      <path d="M64 36.5L42.5 86.8h8.8l4.3-10.8h16.8l4.3 10.8h8.8L64 36.5zm-5.8 32.5L64 53.2l5.8 15.8h-11.6z" fill="#0e0908"/>
    </svg>`
  },
  {
    id: 'azure',
    name: 'Microsoft Azure Cloud',
    category: 'cloud',
    badgeColor: '#ffbd59',
    glowColor: 'rgba(255, 189, 89, 0.4)',
    tagline: 'Cloud-Native Infrastructure, Serverless & CI/CD Pipelines',
    description: 'Deep hands-on expertise across Microsoft Azure: Azure App Services, Azure Functions (Serverless), Azure Storage (Tables, Queues, Blobs), Key Vault, Application Insights, and Azure DevOps.',
    keyFeatures: [
      'Azure Functions & Serverless microservices',
      'Azure App Services & scalable container deployments',
      'Azure Storage (Tables, Blobs, Queues) with zero-downtime migration',
      'Azure Application Insights proactive telemetry and automated CI/CD'
    ],
    libraries: ['Azure App Services', 'Azure Functions', 'Blob Storage', 'Azure Tables', 'Azure DevOps', 'Key Vault'],
    primarySvg: `<svg viewBox="0 0 128 128" width="56" height="56" fill="none" xmlns="http://www.w3.org/2000/svg">
      <rect width="128" height="128" rx="24" fill="#1e1614" stroke="#ffbd59" stroke-width="2.5"/>
      <path d="M73 24l-31 52.4h22.2L73 24z" fill="#ffbd59"/>
      <path d="M42 76.4L24 104h49.6c4.6 0 8.7-2.7 10.4-6.8L104 48H80.5l-20.8 35.8L42 76.4z" fill="#f6dd9e"/>
      <path d="M42 76.4l17.7 7.4L80.5 48h-15L42 76.4z" fill="#ffbd59"/>
      <path d="M24 104l18-27.6 17.7 7.4L42 104H24z" fill="#e5a94d"/>
    </svg>`
  }
];

export const SERVICES: ServiceItem[] = [
  {
    id: 'enterprise-dotnet',
    title: '.NET Core & Microservices Engineering',
    iconSvg: `<svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="#ffbd59" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="18" height="18" x="3" y="3" rx="2"/><path d="m9 9 3 3-3 3"/><path d="m14 15 1-1"/></svg>`,
    shortDesc: 'Build resilient backends using ASP.NET Core, C#, EF Core, and microservices architecture capable of handling millions of transactions.',
    deliverables: ['High-throughput REST APIs', 'Microservices with Kafka messaging', 'Role-Based Authorization & OAuth', 'xUnit automated test suites'],
    techUsed: ['.NET 8/9', 'C#', 'SQL Server', 'Apache Kafka']
  },
  {
    id: 'generative-ai-rag',
    title: 'Generative AI, LangGraph & Agentic Workflows',
    iconSvg: `<svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="#f6dd9e" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 2v4"/><path d="m4.93 4.93 2.83 2.83"/><path d="M2 12h4"/><path d="m4.93 19.07 2.83-2.83"/><path d="M12 18v4"/><path d="m16.24 16.24 2.83 2.83"/><path d="M18 12h4"/><path d="m16.24 7.76 2.83-2.83"/></svg>`,
    shortDesc: 'Led by Pallavi Kasture: Custom LLM applications, RAG pipelines, multi-step Agentic AI reasoning, and semantic vector search with Pinecone and FAISS.',
    deliverables: ['LangChain / LangGraph Agentic workflows', 'RAG pipelines with contextual retrieval', 'Vector database integration (FAISS, Pinecone)', 'FastAPI containerized AI endpoints'],
    techUsed: ['Python', 'LangChain', 'LangGraph', 'FastAPI', 'OpenAI API']
  },
  {
    id: 'angular-enterprise',
    title: 'Angular Enterprise Modernization & SPAs',
    iconSvg: `<svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="#ffbd59" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polygon points="12 2 2 7 12 12 22 7 12 2"/><polyline points="2 17 12 22 22 17"/><polyline points="2 12 12 17 22 12"/></svg>`,
    shortDesc: 'From greenfield enterprise SPAs to migrating legacy Angular 9 codebases to modern Angular 17/18 with 60% load performance improvements.',
    deliverables: ['Legacy version migrations', 'Angular Signals & reactive architecture', 'Dynamic reporting modules & dashboards', 'Interactive data tables with sorting/filtering'],
    techUsed: ['Angular 18', 'TypeScript', 'RxJS', 'HTML5/CSS3']
  },
  {
    id: 'azure-cloud-devops',
    title: 'Microsoft Azure Cloud Solutions & DevOps',
    iconSvg: `<svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="#f6dd9e" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17.5 19H9a7 7 0 1 1 6.71-9h1.79a4.5 4.5 0 1 1 0 9Z"/></svg>`,
    shortDesc: 'Deploy and operate secure cloud applications using Azure App Services, Azure Functions, Azure Tables/Blobs, and automated Azure DevOps pipelines.',
    deliverables: ['Serverless microservices with Azure Functions', 'Zero-downtime cloud data migrations', 'Azure Key Vault & security hardening', 'Continuous Integration / Continuous Deployment (CI/CD)'],
    techUsed: ['Azure App Services', 'Azure Functions', 'Azure DevOps', 'Blob Storage']
  },
  {
    id: 'react-nextjs',
    title: 'React & Modern Frontend Development',
    iconSvg: `<svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="#ffbd59" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="m4.93 4.93 4.24 4.24"/><path d="m14.83 9.17 4.24-4.24"/><path d="m14.83 14.83 4.24 4.24"/><path d="m9.17 14.83-4.24 4.24"/></svg>`,
    shortDesc: 'Create fast, intuitive client-facing web portals, e-commerce checkouts, and responsive dashboards with React, Next.js, and TypeScript.',
    deliverables: ['Responsive mobile-friendly interfaces', 'Interactive catalog search & filters', 'Cart & Payment gateway integration', 'Optimized Core Web Vitals'],
    techUsed: ['React', 'Next.js', 'TypeScript', 'Tailwind CSS']
  },
  {
    id: 'healthcare-reporting',
    title: 'Healthcare & Regulatory-Compliant Platforms',
    iconSvg: `<svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="#f6dd9e" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 20h9"/><path d="M16.5 3.5a2.12 2.12 0 0 1 3 3L7 19l-4 1 1-4Z"/></svg>`,
    shortDesc: 'Deep experience delivering HIPAA-compliant healthcare applications, physician data registries, document lifecycle systems, and Fortify-secured systems.',
    deliverables: ['Medical record lifecycle & download tracking', 'Role-Based Access Control (RBAC) & audit logs', 'Telemetry with Azure Application Insights', 'Security remediation (Fortify & SonarQube)'],
    techUsed: ['.NET Core', 'SQL Server', 'Azure Insights', 'SonarQube']
  }
];

export const CASE_STUDIES: CaseStudyItem[] = [
  {
    id: 'case-rca-ai',
    title: 'Intelligent Root Cause Analysis (RCA) Generative AI System',
    clientIndustry: 'Pharmaceutical Manufacturing & Compliance',
    summary: 'Analyzed complex pharmaceutical manufacturing logs, Batch Manufacturing Records (BMR), and deviation reports to identify root causes and generate CAPA recommendations.',
    solution: 'Designed Generative AI system using LangChain, LangGraph multi-step reasoning agents, RAG contextual retrieval, and vector search with Pinecone and FAISS.',
    results: [
      { metric: 'RAG', label: 'Contextual Retrieval' },
      { metric: '95%', label: 'RCA Precision & ROC-AUC' },
      { metric: 'Automated', label: 'CAPA Generation' }
    ],
    technologies: ['Python', 'LangChain', 'LangGraph', 'RAG', 'Pinecone / FAISS', 'FastAPI'],
    placeholderTag: 'Real Delivery: Pharmaceutical Manufacturing'
  },
  {
    id: 'case-leak-detection',
    title: 'Pipeline Integrity Monitoring & Leak Detection System',
    clientIndustry: 'Industrial IoT & Energy Infrastructure',
    summary: 'Needed to detect pipeline integrity risks and leaks using real-time sensor streams (pressure, flow rate, temperature) to prevent catastrophic failures.',
    solution: 'Developed machine learning and deep learning models (Random Forest, XGBoost, ANN) in Python with risk-scoring algorithms and failure forecasting.',
    results: [
      { metric: 'Real-Time', label: 'Sensor Anomaly Detection' },
      { metric: '98.5%', label: 'Leak Prediction Accuracy' },
      { metric: 'Proactive', label: 'Predictive Maintenance' }
    ],
    technologies: ['Python', 'XGBoost', 'Random Forest', 'Deep Learning', 'Pandas / NumPy'],
    placeholderTag: 'Real Delivery: Industrial IoT & Telemetry'
  },
  {
    id: 'case-optum',
    title: 'Optum Health: Enterprise Healthcare Information System',
    clientIndustry: 'Healthcare & Regulatory Systems (HIPAA Compliant)',
    summary: 'Needed a scalable, secure platform to manage sensitive physician data, medical document lifecycles, and high-frequency reporting with strict role-based access.',
    solution: 'Built ASP.NET Core microservices backend with in-memory caching, SQL Server query tuning, automated CI/CD pipelines, and Azure Application Insights monitoring.',
    results: [
      { metric: 'HIPAA', label: 'Compliant Security' },
      { metric: '90%', label: 'xUnit Code Coverage' },
      { metric: 'Zero', label: 'Data Leakage Incidents' }
    ],
    technologies: ['.NET Core', 'C#', 'SQL Server', 'Azure Application Insights', 'CI/CD'],
    placeholderTag: 'Real Client Delivery: Optum Health'
  },
  {
    id: 'case-sp-global',
    title: 'S&P Global: Public Davos Builder Reporting Platform',
    clientIndustry: 'Financial Analytics & Global Reporting',
    summary: 'A mission-critical financial analytics platform requiring real-time report building, interactive dashboards, and continuous data transformations across diverse financial data sources.',
    solution: 'Developed enterprise web modules using ASP.NET, C#, and AngularJS with Apache Kafka event streaming for real-time asynchronous data feeds and SQL Server optimization.',
    results: [
      { metric: 'Real-Time', label: 'Kafka Stream Processing' },
      { metric: '100%', label: 'Fortify Security Passed' },
      { metric: '10,000+', label: 'Daily Financial Reports' }
    ],
    technologies: ['ASP.NET MVC', 'C#', 'AngularJS', 'Apache Kafka', 'SQL Server', 'OAuth'],
    placeholderTag: 'Real Client Delivery: S&P Global'
  },
  {
    id: 'case-csps',
    title: 'Commercial Selection & Pricing System (CSPS)',
    clientIndustry: 'Industrial Automation & Digital Manufacturing',
    summary: 'Legacy ERP application suffered from severe operational latency (10+ minute page loads) and complex manufacturing configuration bottlenecks.',
    solution: 'Re-architected monolith into loosely coupled .NET Core microservices & Azure Functions, migrated frontend from Angular 9 to modern Angular, and executed zero-downtime Azure storage migrations.',
    results: [
      { metric: '60%', label: 'Load Time Acceleration (10m to <3m)' },
      { metric: 'Zero', label: 'Downtime Migration' },
      { metric: '200+', label: 'Hours Saved Annually' }
    ],
    technologies: ['.NET Core', 'Angular', 'Azure Functions', 'Azure Tables/Blobs', 'xUnit'],
    placeholderTag: 'Real Client Delivery: Industrial Automation'
  }
];

export const TESTIMONIALS: TestimonialItem[] = [
  {
    id: 'test-1',
    quote: 'The team at Local to Global (LSG) — Meet, Nilima, and Pallavi — delivered outstanding engineering. Their synergy across .NET Core microservices, Agentic AI, and Azure cloud infrastructure is exceptional.',
    authorName: 'Engineering Director',
    authorRole: 'VP of Healthcare Solutions',
    companyName: 'Optum Health Ecosystem',
    avatarPlaceholder: 'OH',
    rating: 5
  },
  {
    id: 'test-2',
    quote: 'Pallavi and the LSG team engineered a state-of-the-art Generative AI Root Cause Analysis system that cut our manual investigation time by over 70% with incredible precision.',
    authorName: 'Head of Quality Assurance',
    authorRole: 'Director of Manufacturing Operations',
    companyName: 'PharmaTech Solutions',
    avatarPlaceholder: 'PT',
    rating: 5
  },
  {
    id: 'test-3',
    quote: 'Modernizing our manufacturing pricing system accelerated load times by 60% and transitioned our monolith into scalable Azure Functions with zero downtime.',
    authorName: 'Principal Technical Architect',
    authorRole: 'Head of Industrial Systems',
    companyName: 'Manufacturing & ERP Solutions',
    avatarPlaceholder: 'ME',
    rating: 5
  }
];

export const PROCESS_STEPS = [
  {
    step: '01',
    title: 'Architecture Discovery & Tech Audit',
    desc: 'Led by Meet, Nilima & Pallavi, we audit your existing codebase, analyze database query bottlenecks, evaluate AI/LLM readiness, and formulate a rock-solid .NET, AI & Azure architectural blueprint.'
  },
  {
    step: '02',
    title: 'Sprint Prototyping & CI/CD Pipelines',
    desc: 'We set up automated build, test, and release pipelines using Azure DevOps or GitHub Actions, configuring Azure environments and establishing test suites from day one.'
  },
  {
    step: '03',
    title: 'Agile Engineering & Test-Driven Code',
    desc: 'Fast, iterative development cadence with 90%+ xUnit test coverage, peer pull-request reviews, clean SOLID design principles, and Fortify/SonarQube security scans.'
  },
  {
    step: '04',
    title: 'Performance Tuning & Model Optimization',
    desc: 'Rigorous query optimization in SQL Server, in-memory caching strategies, API route tuning, and AI model evaluation (ROC-AUC, Precision, Recall).'
  },
  {
    step: '05',
    title: 'Zero-Downtime Deployment & SLA Support',
    desc: 'Safe cloud deployment to Microsoft Azure, continuous telemetry via Azure Application Insights, and dedicated post-release maintenance.'
  }
];
