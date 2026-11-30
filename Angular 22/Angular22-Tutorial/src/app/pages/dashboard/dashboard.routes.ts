import { Routes } from "@angular/router";
import { Dashboard } from "./dashboard";
import { DashboardHome } from "../dashboard-home/dashboard-home";
import { Profile } from "../profile/profile";
import { Orders } from "../orders/orders";
import { Settings } from "../settings/settings";
import { dashChildGuard } from "../../guards/dash-child-guard";
import { unsavedChangesGuard } from "../../guards/unsaved-changes-guard";

export const DASHBOARD_ROUTES : Routes = [
    {
        path: '', //'pages/dashboard',
        component: Dashboard,
        canActivateChild: [dashChildGuard],
        children:[
            {
                path:'',
                redirectTo: 'dashboardhome',                
                pathMatch: 'full'
            },
            {
                path: 'dashboardhome',
                component: DashboardHome
            },
            {
                path: 'profile',
                component: Profile,
                canDeactivate: [unsavedChangesGuard]
            },
            {
                path: 'settings',
                // component: Settings
                loadComponent: () => import('../settings/settings').then(c => c.Settings)
            },
            {
                path: 'orders',
                component: Orders
            },
        ],
    },
]
    