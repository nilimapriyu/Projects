export interface TechStackItem {
  id: string;
  name: string;
  category: 'cloud' | 'backend' | 'frontend';
  badgeColor: string;
  glowColor: string;
  tagline: string;
  description: string;
  keyFeatures: string[];
  libraries: string[];
  primarySvg: string;
}

export interface ServiceItem {
  id: string;
  title: string;
  iconSvg: string;
  shortDesc: string;
  deliverables: string[];
  techUsed: string[];
}

export interface CaseStudyItem {
  id: string;
  title: string;
  clientIndustry: string;
  summary: string;
  solution: string;
  results: { metric: string; label: string }[];
  technologies: string[];
  placeholderTag: string;
}

export interface TeamMember {
  id: string;
  name: string;
  role: string;
  qualification: string;
  location: string;
  experienceYears: string;
  bio: string;
  primarySpecialties: string[];
  keyAchievements: string[];
  email: string;
  phone: string;
  avatarText: string;
}

export interface TestimonialItem {
  id: string;
  quote: string;
  authorName: string;
  authorRole: string;
  companyName: string;
  avatarPlaceholder: string;
  rating: number;
}

export interface CompanyConfig {
  name: string;
  shortName: string;
  tagline: string;
  email: string;
  phone: string;
  address: string;
  workingHours: string;
  logoSvg: string;
  stats: {
    projectsCompleted: string;
    uptimeSla: string;
    seniorEngineers: string;
    performanceBoost: string;
  };
  socialLinks: {
    github: string;
    linkedin: string;
    twitter: string;
    azureMarketplace: string;
  };
}
