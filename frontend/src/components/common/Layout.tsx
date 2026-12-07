"use client";

import React, { ReactNode, useState } from "react";
import { cn } from "@/lib/utils";
import { Menu, X } from "lucide-react";

interface SidebarItem {
  label: string;
  href: string;
  icon?: ReactNode;
  active?: boolean;
  children?: SidebarItem[];
}

interface LayoutProps {
  sidebar?: SidebarItem[];
  children: ReactNode;
  header?: ReactNode;
  footer?: ReactNode;
}

export const Layout: React.FC<LayoutProps> = ({
  sidebar = [],
  children,
  header,
  footer,
}) => {
  const [sidebarOpen, setSidebarOpen] = useState(true);

  return (
    <div className="flex h-screen bg-gray-100">
      {/* Sidebar */}
      <div
        className={cn(
          "transition-all duration-300 bg-gray-900 text-white overflow-hidden",
          sidebarOpen ? "w-64" : "w-20"
        )}
      >
        <div className="flex items-center justify-between h-16 px-4 border-b border-gray-800">
          {sidebarOpen && <h1 className="font-bold text-lg">SISORACONTA</h1>}
          <button
            onClick={() => setSidebarOpen(!sidebarOpen)}
            className="p-1 hover:bg-gray-800 rounded transition-colors"
          >
            {sidebarOpen ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
          </button>
        </div>

        <nav className="flex-1 overflow-y-auto py-4">
          {sidebar.map((item, index) => (
            <SidebarLink
              key={index}
              item={item}
              collapsed={!sidebarOpen}
            />
          ))}
        </nav>
      </div>

      {/* Main Content */}
      <div className="flex-1 flex flex-col">
        {/* Header */}
        {header && (
          <div className="bg-white shadow">
            {header}
          </div>
        )}

        {/* Content */}
        <main className="flex-1 overflow-y-auto p-6">
          {children}
        </main>

        {/* Footer */}
        {footer && (
          <div className="bg-white border-t border-gray-200">
            {footer}
          </div>
        )}
      </div>
    </div>
  );
};

Layout.displayName = "Layout";

interface SidebarLinkProps {
  item: SidebarItem;
  collapsed: boolean;
  level?: number;
}

const SidebarLink: React.FC<SidebarLinkProps> = ({
  item,
  collapsed,
  level = 0,
}) => {
  const [expanded, setExpanded] = useState(false);

  return (
    <div>
      <a
        href={item.href}
        className={cn(
          "flex items-center gap-3 px-4 py-2.5 transition-colors mx-2 rounded",
          item.active
            ? "bg-blue-600 text-white"
            : "text-gray-300 hover:bg-gray-800"
        )}
      >
        {item.icon && <span className="flex-shrink-0">{item.icon}</span>}
        {!collapsed && <span className="text-sm font-medium">{item.label}</span>}
        {!collapsed && item.children && (
          <span className="ml-auto">
            {expanded ? "▼" : "▶"}
          </span>
        )}
      </a>

      {/* Submenu */}
      {!collapsed && item.children && expanded && (
        <div className="ml-2 border-l border-gray-700">
          {item.children.map((child, index) => (
            <SidebarLink
              key={index}
              item={child}
              collapsed={collapsed}
              level={level + 1}
            />
          ))}
        </div>
      )}
    </div>
  );
};

SidebarLink.displayName = "SidebarLink";

interface HeaderProps {
  title?: string;
  subtitle?: string;
  actions?: ReactNode;
}

export const Header: React.FC<HeaderProps> = ({ title, subtitle, actions }) => {
  return (
    <div className="px-6 py-4 flex items-center justify-between">
      <div>
        {title && <h1 className="text-2xl font-bold text-gray-900">{title}</h1>}
        {subtitle && <p className="text-gray-600 mt-1">{subtitle}</p>}
      </div>
      {actions && <div className="flex gap-2">{actions}</div>}
    </div>
  );
};

Header.displayName = "Header";

interface PageProps {
  title?: string;
  subtitle?: string;
  actions?: ReactNode;
  children: ReactNode;
}

export const Page: React.FC<PageProps> = ({
  title,
  subtitle,
  actions,
  children,
}) => {
  return (
    <div className="space-y-6">
      {(title || subtitle || actions) && (
        <Header title={title} subtitle={subtitle} actions={actions} />
      )}
      <div className="bg-white rounded-lg shadow p-6">
        {children}
      </div>
    </div>
  );
};

Page.displayName = "Page";
