namespace Krulos;

public class EquipmentProblem
{


    public static Dictionary<string, string> getProblemsForEquipment(string equipment)
    {

        switch (equipment)
        {
            case "POS": return posProblems(); break;
            case "PinPad": return pinpadProblems(); break;
            case "FCC": return fccProblems(); break;
            case "MiniPOS": return miniPosProblems(); break;
            case "EPS": return epsProblems(); break;
            case "BOS": return bosProblems(); break;
            case "NETWORK": return networkProblems(); break;
            case "HORUS": return horusProblems(); break;
            default: return otherProblems(); break;
        }
    }

    public static Dictionary<string, string> horusProblems()
    {
        return new Dictionary<string, string> {
            {"Yellow triangles", "{0} is showing yellow triangles in pumps" },
            {"Red Crosses", "{0} is showing red crosses in pumps" },
            {"Drive-off not registered", "a drive-off has not been registered in Horus with the following details: \n" },
            {"Other", "there is an issue with {0}" }
        };
    }

    public static Dictionary<string, string> networkProblems()
    {
        return new Dictionary<string, string> {
            {"Network is down", "the network is down" },
            {"Network is slow", "the network is slow" },
            {"Network is unstable", "the network is unstable" },
            {"EX2300 Switch","the switch is not working" },
            {"SRX320 Router","the router is not working" },
            {"Other", "there is another issue with the network" }
        };
    }

    public static Dictionary<string, string> bosProblems()
    {
        return new Dictionary<string, string>
        {
            { "Shift/Transactions missing", "shift X from XX/XX/XXXX is missing transactions/has a variance of X Euros" },
            { "Shift reconciliation problem", "they have issues while trying to reconciliate a shift" },
            { "Date/Time is incorrect", "{0} has incorrect date/time" },
            { "Not pingable/reachable/offline", "{0} is not pingable/reachable/offline" },
            { "Not opening/Doesnt Start", "{0} does not open/start" },
            { "AAEON issues", "they have issues with AAEON " },
            { "Ocorreram erros no backoffice...", "{0} displays error 'Ocorreram erros no backoffice...'" },
            { "Erro na importacao do ficheiro", "{0} displays error 'Erro na importacao do ficheiro'" },
            { "Introduza chave de Ativacao/Activation screen", "{0} displays screen requesting to enter activation key" },
            { "Not responding/Freezing", "{0} is not responding/freezing" },
            { "Cant generate/print reports or labels", "they cant generate/print reports or labels and displays error ''"},
            { "SONAE order is not received", "SONAE/ENI order made via BOS has not been received" },
            { "Printer not working", "BOS printer is not working" },
            { "Error 'Nao foram encontradas transacoes por...'", "{0} is displaying error 'Nao foram encontradas transacoes por...'"},
            { "Error, issues and questions about reports","there are errors in report in BOS"},
            { "VPN access to NetBOS", "they need access to NetBOS remotely through their private pc" },
            { "Other", ""}
        };
    }

    public static Dictionary<string, string> miniPosProblems()
    {
        return new Dictionary<string, string>
        {
            { "Blank screen/Not starting up", "{0} has a blank screen/is not starting up" },
            { "Menu is in English", "{0} has the menu in English" },
            { "MiniPOS scanner is not working", "{0} has a scanner that is not working" },
            { "Time is incorrect", "{0} has incorrect time" },
            { "Physical damage", "{0} has physical damage" },
            { "Error 'Nao inicializado'", "{0} is displaying error 'Nao inicializado'" },
            { "Touchscreen is not working", "{0} has a touchscreen that is not working" },
            { "Is not printing", "{0} is not printing" },
            { "Error 'Invalid Loyalty card'", "{0} is displaying error 'Invalid Loyalty card'" },
            { "IOU is not working", "{0} has an IOU that is not working" },
            { "Other", "{0} has an issue with " }
        };
    }
    public static Dictionary<string, string> epsProblems()
    {
        return new Dictionary<string, string>
        {
            { "Not pingable/reachable/offline", "{0} is not pingable/reachable/offline" },
            { "No cards transactions possible", "no cards transactions possible" },
            { "Offline after power failure", "{0} is offline after power failure" },
            { "Error 'Site or Application Unknown'", "{0} is displaying error 'Site or Application Unknown' in logs" },
            { "Single Routex card", "there is a single Routex card issue" },
            { "Single transaction", "there is a single transaction issue" },
            { "UTA, DKV or LOMO cards are not working", "UTA, DKV or LOMO cards are not working" },
            { "All BP Cards not working", "all BP Cards are not working" },
            { "Error in logs 'HostResultCode=98'", "EPS shows error in logs 'HostResultCode=98'" },
            { "Error 'Erro de sistema' in logs", "EPS shows error 'Erro de sistema' in logs" },
            { "Other", " " }
        };
    }

    public static Dictionary<string, string> posProblems()
    {
        return new Dictionary<string, string>
        {
            { "Slow/Frozen",                                    "{0} is slow/frozen" },
            { "Scanner is not working",                         "scanner on {0} is not working" },
            { "Error 'EPS sem LOGIN'",                          "{0} is displaying error 'EPS sem LOGIN'" },
            { "Fuel payment is stuck/disappeared",              "there is a stuck/disappeared fuel payment on {0}" },
            { "Not possible to access MENU CARTOES",            "is not possible to access MENU CARTOES on {0}" },
            { "Not possible to refund prepayment",              "is not possible to refund prepayment on {0}/PUMP X/Fuel X/Amount X Euros" },
            { "Error 'A gaveta esta aberta'",                   "{0} is displaying error 'A gaveta esta aberta'" },
            { "Error 'Serv Assin Inop'",                        "{0} is displaying error 'Serv Assin Inop'" },
            { "Down/Doesnt start/Sudden reboot",                "{0} is down/not starting/suddenly rebooting" },
            { "Printer is not working",                         "{0} printer is not working" },
            { "Cashdrawer is not opening/closing",              "{0} cashdrawer is not opening/closing" },
            { "Not possible to make prepayment",                "they cannot make prepayments on {0}" },
            { "Routex/Fleetcard prepayment cannot be refunded", "Routex/Fleetcard prepayment cannot be refunded on {0}" },
            { "No receipts in transaction history",             "{0} is not showing receipts in transaction history" },
            { "Error 'Anomalia 100/130/160'",                   "{0} is displaying error 'Anomalia 100/130/160'" },
            { "Error 'Processo em linha abortado'",             "{0} is displaying error 'Processo em linha abortado'" },
            { "Incorrect fuel prices",                          "{0} is displaying incorrect fuel prices" },
            { "Other",                                          "{0} is experiencing an issue with " },
        };
    }

    public static Dictionary<string, string> pinpadProblems()
    {
        return new Dictionary<string, string>
        {
            { "Alert Irruption", "{0} is displaying error 'Alert Irruption'" },
            { "Anomalia 100/130/160", "{0} is displaying error 'Anomalia 100/130/160'" },
            { "Is stolen", "{0} was stolen" },
            { "Physical damage", "{0} has physical damage" },
            { "Cable is damaged", "{0} has a damaged cable" },
            { "Processo em linha abortado", "{0} is displaying error 'Processo em linha abortado'" },
            { "Fora de servico'/'Fazer Fecho supervisor'", "{0} is displaying error 'Fora de servico'/'Fazer Fecho supervisor'" },
            { "Frozen / 'Welcome to BP/Bem vindo a BP'", "{0} is frozen and only displaying 'Welcome to BP/Bem vindo a BP'" },
            { "Screen is blank", "{0} has a blank screen" },
            { "Blocked/Frozen/Not responding", "{0} is blocked, frozen, or not responding" },
            { "Contactless is not working", "{0} has issues with contactless" },
            { "Erro de transacao", "{0} is displaying error 'Erro de transacao'" },
            { "Chip reader issue", "{0} has issues with the chip reader" },
            { "Magnetic stripe is not reading cards", "{0} has issues with the magnetic stripe reader" },
            { "Operacao Anulada", "{0} is displaying error 'Operacao Anulada'" },
            { "Transacao nao permitida", "{0} is displaying error 'Transacao nao permitida'" },
            { "Retire Cartao", "{0} is displaying error 'Retire Cartao'" },
            { "MBWay Qrcode not showing", "{0} is not showing the MBWay Qrcode" },
            { "Other", "{0} is experiencing an issue with " }
        };
    }

    public static Dictionary<string, string> fccProblems()
    {
        return new Dictionary<string, string> {
            { "All Pumps are not working/crossed/greyed",  "all pumps are not working/crossed/greyed" },
            { "One/Single pump is not working/crossed/greyed",  "pump ? is not working/crossed/greyed" },
            { "One grade on all pumps", "fuel  is not dispensing/working on all pumps" },
            { "Other", "there is an issue with " }
        };
    }

    public static Dictionary<string, string> otherProblems()
    {
        return new Dictionary<string, string> {
            {"Admin PC (Non-BOS)", "Admin PC has issue with " },
            {"Power outage", "there is no power at the station" },
            {"Forecourt issue", "there is a problem with " },
            {"CCTV", "there is an issue with the CCTV system" },
            {"Other", "there is an issue with" }
        };
    }
}