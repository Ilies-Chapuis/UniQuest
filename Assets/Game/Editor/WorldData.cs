namespace UniQuest.EditorTools
{
    public static class WorldData
    {
        // Le boss dont la défaite termine le jeu
        public const string FinalBossId = "amalgame";

        public const string Map =
            "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT\n" +
            "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT~~~XXXXXXXXXXX\n" +
            "TT.......Y....T...T......sssssssssssss~~~pfpffffffpX\n" +
            "TTT..*.*....\"TTT\"........srrrrrsssssss~~~ffffffffffX\n" +
            "TTY*........\"TT\"\",,,,....srrrrrsssrrrs~~~ffffffffffX\n" +
            "TT..***.,,,T\".\"\"\",.......srrrrrssrrrrs~~~XXffffppffX\n" +
            "TT........,.T\"\"\"\",.....T.srrrrrssrsrrs~~~pppfpfffXpX\n" +
            "TT...T....,.\"\"\"T\",....T..srrrrsssrrrrs~~~fpfpfffpffX\n" +
            "TT.\".\"\".\".,......,T\"\"\"\"\".srrssrssrrrrs~~~fpfXfffpfXX\n" +
            "TT.\".Y\"T\".,....YT,.\"T\"\"\".sssss~~ssssss~~~ffffffffffX\n" +
            "TT.\"\"T\".T.,..T...,.\"\".Y\".sssss~~ssssss~~~fppfffpffpX\n" +
            "TT.\"\"\"\"\"\".,.Y..T.,..T...Tsssssssssssss~~~fpfpffpfppX\n" +
            "TT........,,,,,,,,,,,,,,,,,,,,,,,,ssss~~~pXpfffffffX\n" +
            "TTT.....T.,..T.T.T..Y....ss,sssss,ssss~~~ppffpffpppX\n" +
            "TT.TT.....,...TTT\".\"\"\"...ss,sssss,ssss~~~ffffpfpXffX\n" +
            "TTT.\"TT\"..,.T..T\"\"\"T\"\"...ss,~~~ss,ssss~~~fpffpfppffX\n" +
            "TT..\".T\"..,Y...\"\"\"\"\"\"Y.T.ss,~~~ss,ssss~~~pXfpXfffffX\n" +
            "TT..\"\"T\"..,....T.T\".\"\"...ss,sssss,ssss~~~fffXpffpffX\n" +
            "TTT.\"\"\"..Y,....T.T.......ss,sssss,,,,,===ffffffpfffX\n" +
            "TT..T..YT.,...T.......TY.ss,ssssssssss~~~fffffppppfX\n" +
            "TT..T.TT..,TY....Y.......ss,sssrrrrrrs~~~fffpfpfffpX\n" +
            "TTTTTTTTTT,TTTTTTTTTTTTTTss,sssrrrsrrs~~~pfffffffffX\n" +
            "TT.*......,*..*......*TTTss,sssrrrrrrs~~~fffpfffpXfX\n" +
            "TT..RRRRR.,..RRRRR....TTTss,sssrrrrrss~~~pffXfpfffpX\n" +
            "TT.*RRRRR.,..RRRRR....TTTsr,rrrrrrrrrs~~~fffffXffpfX\n" +
            "TT..HHDHH*,..HHDHH....TTTsr,rrrsssssss~~~fpffffffffX\n" +
            "TT........,*..........TTTss,rrssssssss~~~ffffffppffX\n" +
            "TT,,,,,,,,,,,,,,,,,,,,TTTsr,rrrsss~~~s~~~fffpffpffpX\n" +
            "TT....*.*....*........TTTsr,rrrsss~~~s~~~ffffpffpXpX\n" +
            "TT..RRRRR.............TTTsr,rsssss~~~s~~~ffffffffppX\n" +
            "TT..RRRRR.............TTTsr,rrrsssssss~~~XffXffffppX\n" +
            "TT..HHDHH..........*..TTTsssssssssssss~~~fffffpffffX\n" +
            "TT.......*............TTTsssssssssssss~~~pfffpfffpXX\n" +
            "TT....*......FFFFFFFF.TTTsssssssssssss~~~ppXfXfffpfX\n" +
            "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT~~~XXXXXXXXXXX\n" +
            "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT\n";

        public static readonly WorldZone[] Zones =
        {
            new WorldZone { Name = "Village", X = 0, Y = 0, W = 22, H = 15, Table = null },
            new WorldZone { Name = "Forêt des larves", X = 0, Y = 15, W = 25, H = 21, Table = "foret" },
            new WorldZone { Name = "Marais englouti", X = 25, Y = 0, W = 16, H = 36, Table = "marais" },
            new WorldZone { Name = "Le Nid", X = 41, Y = 0, W = 11, H = 36, Table = "marais" },
        };

        public static readonly WorldEntity[] Entities =
        {
            new WorldEntity { Kind = "start", X = 10, Y = 7 },
            new WorldEntity { Kind = "sign", X = 11, Y = 13, Id = "panneau_village", Lines = new[] { "Nord : la Forêt des larves.", "Il est interdit de nourrir les larves. Et de les caresser." } },
            new WorldEntity { Kind = "npc", X = 17, Y = 7, Id = "ancien", Name = "L'Ancien", Sprite = "Ancien", Lines = new[] { "Trochu ! Tu tiens encore ton casque à la main ?", "Les larves sortent du Nid, au-delà du marais. Elles mangent tout : les poules, les clôtures, le vieux Gérard...", "Il faut détruire la Mère-Larve. Mais un chevalier maudit garde le pont.", "Va voir le Docteur Bec, il connaît les larves mieux que personne." }, After = new[] { "Le Nid est à l'est, après le pont du marais.", "Et mets ce casque sur ta tête, enfin !" } },
            new WorldEntity { Kind = "merchant", X = 13, Y = 5, Id = "marchand", Name = "Fernand le marchand", Sprite = "Marchand", Items = new[] { "potion", "grande_potion", "ether", "pain", "rage", "tonique" }, Lines = new[] { "Approchez, approchez ! Potions, élixirs, pain presque frais !", "Je prends l'or. Pas les yeux de larve, merci." }, After = new[] { "Re-bonjour ! On regarde ce qui est en vente ?" } },
            new WorldEntity { Kind = "healer", X = 6, Y = 3, Id = "soeur_agathe", Name = "Sœur Agathe", Sprite = "SoeurAgathe", Lines = new[] { "Que la lumière vous garde. Laissez-moi panser ces morsures." } },
            new WorldEntity { Kind = "recruit", X = 14, Y = 9, Id = "docteur_bec", Name = "Docteur Bec", Sprite = "DocteurBec", Joins = "docteur_bec", Lines = new[] { "Des larves ? Fascinant. Absolument fascinant.", "Je pourrais venir avec vous. Pour la science. Et parce que vous allez avoir besoin de quelqu'un pour vous recoudre." }, Accept = new[] { "Excellent. Je prends mon scalpel. Et mes notes." }, Refuse = new[] { "Hm. Revenez quand vous saignerez." } },
            new WorldEntity { Kind = "npc", X = 18, Y = 4, Id = "villageoise", Name = "Margot", Sprite = "Villageoise", Lines = new[] { "Les larves ont peur de la lumière, à ce qu'on dit.", "Le vieux Gaspard vit dans la forêt avec sa lanterne. Il est un peu bizarre, mais gentil." } },
            new WorldEntity { Kind = "npc", X = 3, Y = 9, Id = "villageois", Name = "Bastien", Sprite = "Villageois", Lines = new[] { "Si une larve traîne trop longtemps en combat, elle mue et devient un amas.", "Et elles chassent en meute, maintenant. Moralité : tape vite. Tape fort." } },
            new WorldEntity { Kind = "chest", X = 16, Y = 3, Id = "coffre_village", Items = new[] { "potion:2" } },
            new WorldEntity { Kind = "recruit", X = 6, Y = 30, Id = "gaspard", Name = "Gaspard", Sprite = "Gaspard", Joins = "gaspard", Lines = new[] { "Hein ? Qui va là ? Ah, c'est toi, le garçon au casque.", "Les larves détestent ma lanterne. Je pourrais vous accompagner : c'est plus prudent que de rester seul ici." }, Accept = new[] { "J'allume la lanterne. Suivez la lumière." }, Refuse = new[] { "Bon. Je garde la lanterne allumée, au cas où." } },
            new WorldEntity { Kind = "recruit", X = 14, Y = 19, Id = "gerard", Name = "Gérard", Sprite = "Gerard", Joins = "gerard", Lines = new[] { "Trochu ! C'est moi, Gérard ! Les larves m'ont mangé... un peu. Juste le bras.", "Il a des yeux, maintenant. Regarde, il te fait coucou !", "J'ai une revanche à prendre. Je viens avec toi ?" }, Accept = new[] { "Super ! Le bras est content aussi. Je crois." }, Refuse = new[] { "Pas de souci. Je reste ici. Le bras a faim, de toute façon." } },
            new WorldEntity { Kind = "chest", X = 4, Y = 32, Id = "coffre_clairiere", Key = "cle_rouillee", Items = new[] { "or:150" } },
            new WorldEntity { Kind = "chest", X = 21, Y = 32, Id = "coffre_cle", Items = new[] { "or:40", "cle_rouillee:1" } },
            new WorldEntity { Kind = "sign", X = 11, Y = 22, Id = "panneau_foret", Lines = new[] { "Ouest : clairière du vieux Gaspard.", "Est : Marais englouti. Dangereux." } },
            new WorldEntity { Kind = "npc", X = 29, Y = 24, Id = "pecheur", Name = "Le pêcheur", Sprite = "Pecheur", Lines = new[] { "Un chevalier se tient sur le pont depuis des années. Noyé, mais debout.", "Le fer craint l'alchimie, à ce qu'on raconte. Et la lumière craint le fer." } },
            new WorldEntity { Kind = "chest", X = 26, Y = 4, Id = "coffre_marais", Items = new[] { "or:80" } },
            // Meutes visibles qui errent (contact = combat)
            new WorldEntity { Kind = "roamer", X = 4, Y = 28, Id = "meute_foret_1", Enemy = "larve" },
            new WorldEntity { Kind = "roamer", X = 20, Y = 30, Id = "meute_foret_2", Enemy = "larve,larve" },
            new WorldEntity { Kind = "roamer", X = 12, Y = 27, Id = "meute_foret_3", Enemy = "larve" },
            new WorldEntity { Kind = "roamer", X = 20, Y = 19, Id = "meute_foret_4", Enemy = "larve,larve_rouillee" },
            new WorldEntity { Kind = "roamer", X = 30, Y = 30, Id = "meute_marais_1", Enemy = "larve_acide" },
            new WorldEntity { Kind = "roamer", X = 35, Y = 21, Id = "meute_marais_2", Enemy = "larve_acide,larve_rouillee" },
            new WorldEntity { Kind = "roamer", X = 30, Y = 12, Id = "meute_marais_3", Enemy = "larve_rouillee,larve_acide,larve" },
            new WorldEntity { Kind = "roamer", X = 34, Y = 5, Id = "meute_marais_4", Enemy = "larve_acide" },
            new WorldEntity { Kind = "roamer", X = 44, Y = 24, Id = "meute_nid_1", Enemy = "larve_acide,larve_acide" },
            new WorldEntity { Kind = "roamer", X = 47, Y = 12, Id = "meute_nid_2", Enemy = "larve_rouillee,larve_acide,larve_acide" },
            new WorldEntity { Kind = "boss", X = 39, Y = 17, Id = "chevalier_englouti", Name = "Chevalier Englouti", Enemy = "chevalier_englouti", Lines = new[] { "... Nul ne traverse.", "... Le Nid... doit... grandir." }, Victory = new[] { "Le chevalier s'effondre dans l'eau noire.", "Le pont est libre. Au loin, quelque chose palpite." } },
            new WorldEntity { Kind = "chest", X = 43, Y = 4, Id = "coffre_nid", Items = new[] { "grande_potion:2" } },
            new WorldEntity { Kind = "boss", X = 46, Y = 32, Id = "mere_larve", Name = "Mère-Larve", Enemy = "mere_larve", Lines = new[] { "Le sol respire. Des centaines d'yeux s'ouvrent en même temps.", "SKRRRRAAAAAAH !" }, Victory = new[] { "La Mère-Larve se dégonfle dans un bruit atroce.", "Mais le Nid n'a pas dit son dernier mot : les Amas rampent vers sa carcasse...", "... et fusionnent dans un bruit de succion abominable.", "Quelque chose se dresse derrière elle. Quelque chose avec beaucoup trop d'yeux." } },
            new WorldEntity { Kind = "boss", X = 46, Y = 31, Id = "amalgame", Name = "L'Amalgame", Enemy = "amalgame", AppearsAfter = "mere_larve", Escort = new[] { "amas" }, Lines = new[] { "Toutes ses bouches parlent en même temps.", "NOUS SOMMES LE NID. NOUS SOMMES TOUT LE NID." }, Victory = new[] { "L'Amalgame se défait en mille morceaux qui ne bougent plus.", "Les larves du pays se figent, puis se dessèchent.", "Trochu met enfin son casque sur sa tête. Il est à l'envers." } },
        };
    }
}
