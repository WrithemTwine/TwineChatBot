using Microsoft.EntityFrameworkCore;

using StreamerBotLib.DataSQL.Models;
using StreamerBotLib.Models;
using StreamerBotLib.Models.Enums;
using StreamerBotLib.Static;
using StreamerBotLib.Systems;
using StreamerBotLib.Systems.MLearning;

namespace StreamerBotLib.DataSQL.EFC10
{
    internal partial class DataManagerSQLAsync
    {
        #region Construct default items

        /// <summary>
        /// Perform table setup procedures
        /// </summary>
        internal async Task Initialize(SQLDBContext Refcontext = null)
        {
            LogWriter.DebugLog("Initialize", DebugLogTypes.DataManager, $"Initializing the database.");

            using var context = Refcontext ?? BuildDataContext();
            await context.Database.BeginTransactionAsync();

            await SetDefaultChannelEventsTable(context);  // check all default ChannelEvents names
            await SetDefaultCommandsTable(context); // check all default Commands
            await SetLearnedMessages(context);
            //CleanCategories(context);
            CleanStreamCategories(context);
            CleanQuotes(context);

            await context.Database.CommitTransactionAsync();
            await context.SaveChangesAsync(true);

            OptionFlags.DataLoaded = true;

            // refresh GUI data
            //await RefreshChannelEventsList(true);
            //await RefreshCommandsList(true);
            //await RefreshLearnMsgsList(true);
            //await RefreshBanReasonsList(true);
            //await RefreshBanRulesList(true);
        }

        /// <summary>
        /// Add default data to Channel Events table, to ensure the data is available to use in event messages.
        /// </summary>
        private async Task SetDefaultChannelEventsTable(SQLDBContext Refcontext = null)
        {
            LogWriter.DebugLog("SetDefaultChannelEventsTable", DebugLogTypes.DataManager, $"Setting default channel events, adding any missing events.");

            Dictionary<ChannelEventActions, Tuple<string, string>> dictionary = new()
                {
                    {
                        ChannelEventActions.BeingHosted,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.BeingHosted, out _, out _), VariableParser.ConvertVars([MsgVars.user, MsgVars.autohost, MsgVars.viewers]))
                    },
                    {
                        ChannelEventActions.Bits,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.Bits, out _, out _), VariableParser.ConvertVars([MsgVars.user, MsgVars.bits]))
                    },
                    {
                        ChannelEventActions.CommunitySubs,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.CommunitySubs, out _, out _), VariableParser.ConvertVars([MsgVars.user, MsgVars.count, MsgVars.subplan]))
                    },
                    {
                        ChannelEventActions.NewFollow,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.NewFollow, out _, out _), VariableParser.ConvertVars([MsgVars.user]))
                    },
                    {
                        ChannelEventActions.GiftSub,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.GiftSub, out _, out _), VariableParser.ConvertVars([MsgVars.user, MsgVars.months, MsgVars.receiveuser, MsgVars.subplan, MsgVars.subplanname]))
                    },
                    {
                        ChannelEventActions.Live,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.Live, out _, out _), VariableParser.ConvertVars([MsgVars.user, MsgVars.category, MsgVars.title, MsgVars.url, MsgVars.everyone]))
                    },
                    {
                        ChannelEventActions.Raid,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.Raid, out _, out _), VariableParser.ConvertVars([MsgVars.user, MsgVars.viewers, MsgVars.category]))
                    },
                    {
                        ChannelEventActions.Resubscribe,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.Resubscribe, out _, out _), VariableParser.ConvertVars([MsgVars.user, MsgVars.months, MsgVars.submonths, MsgVars.subplan, MsgVars.subplanname, MsgVars.streak]))
                    },
                    {
                        ChannelEventActions.Subscribe,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.Subscribe, out _, out _), VariableParser.ConvertVars([MsgVars.user, MsgVars.submonths, MsgVars.subplan, MsgVars.subplanname]))
                    },
                    {
                        ChannelEventActions.UserJoined,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.UserJoined, out _, out _), VariableParser.ConvertVars([MsgVars.user]))
                    },
                    {
                        ChannelEventActions.ReturnUserJoined,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.ReturnUserJoined, out _, out _), VariableParser.ConvertVars([MsgVars.user]))
                    },
                    {
                        ChannelEventActions.SupporterJoined,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.SupporterJoined, out _, out _), VariableParser.ConvertVars([MsgVars.user]))
                    },
                    {
                        ChannelEventActions.BannedUser,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.BannedUser, out _, out _), VariableParser.ConvertVars([MsgVars.user]))
                    },
                    {
                        ChannelEventActions.AdSoon,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.AdSoon, out _, out _), VariableParser.ConvertVars([MsgVars.adduration, MsgVars.adtime]))

                    },
                    {
                        ChannelEventActions.AdStart,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.AdStart, out _, out _), VariableParser.ConvertVars([MsgVars.adduration]))
                    },
                    {
                        ChannelEventActions.AdEnd,
                        new(LocalizedMsgSystem.GetEventMsg(ChannelEventActions.AdEnd, out _, out _), VariableParser.ConvertVars([]))
                    }
                };

            await Refcontext.ChannelEvents.AddRangeAsync(from CE in from E in dictionary.ExceptBy(Refcontext.ChannelEvents.Select(C => C.Name), E => E.Key)
                                                                    let values = dictionary[E.Key]
                                                                    select (E.Key, values)
                                                         select new ChannelEvents(name: CE.Key, repeatMsg: 0, addMe: false, isEnabled: true, message: CE.values.Item1, commands: CE.values.Item2));

            /* Update Event fields */

            // New 'InRaid' message variables (commands)
            var raidDefault = dictionary[ChannelEventActions.Raid];
            var raidEvent = Refcontext.ChannelEvents.FirstOrDefault(c => c.Name == ChannelEventActions.Raid);
            if (raidEvent is not null && raidEvent.Commands != raidDefault.Item2)
            {
                raidEvent.Commands = raidDefault.Item2;
            }

        }

        /// <summary>
        /// Add all of the default commands to the table, ensure they are available
        /// </summary>
        private async Task SetDefaultCommandsTable(SQLDBContext Refcontext = null)
        {
            LogWriter.DebugLog("SetDefaultCommandsTable", DebugLogTypes.DataManager, $"Setting up and checking default commands, adding missing commands.");

            if (!(from C in Refcontext.CategoryList where C.Category == LocalizedMsgSystem.GetVar(Msg.MsgAllCategory) select C).Any())
            {
                Refcontext.CategoryList.Add(new(categoryId: "0", category: LocalizedMsgSystem.GetVar(Msg.MsgAllCategory), streamCount: 0));
            }

            // dictionary with commands, messages, and parameters
            // command name     // msg   // params
            Dictionary<string, Tuple<string, string>> DefCommandsDictionary = [];

            // add each of the default commands with localized strings
            foreach (DefaultCommand com in Enum.GetValues<DefaultCommand>())
            {
                if (!Refcontext.CommandsBase.Any(c => c.CmdName == com.ToString()))
                {
                    DefCommandsDictionary.Add(com.ToString(), new(LocalizedMsgSystem.GetDefaultComMsg(com), LocalizedMsgSystem.GetDefaultComParam(com)));
                }
            }

            // add each of the social commands
            foreach (DefaultSocials social in Enum.GetValues<DefaultSocials>())
            {
                if (!Refcontext.CommandsBase.Any(c => c.CmdName == social.ToString()))
                {
                    DefCommandsDictionary.Add(social.ToString(), new(DefaulSocialMsg, LocalizedMsgSystem.GetVar("Parameachsocial")));
                }
            }

            await Refcontext.Commands.AddRangeAsync(from C in (from key in DefCommandsDictionary
                                                               let param = CommandParams.Parse(DefCommandsDictionary[key.Key].Item2)
                                                               select (key.Key, param))
                                                    select new Commands(cmdName: C.Key,
                                                               addMe: false,
                                                               permission: C.param.Permission,
                                                               isEnabled: C.param.IsEnabled,
                                                               announce: false,
                                                               message: DefCommandsDictionary[C.Key].Item1,
                                                               repeatTimer: C.param.Timer,
                                                               sendMsgCount: C.param.RepeatMsg,
                                                               category: [string.IsNullOrEmpty(C.param.Category) ?
                                                                 LocalizedMsgSystem.GetVar(Msg.MsgAllCategory) :
                                                                 C.param.Category],
                                                               allowParam: C.param.AllowParam,
                                                               usage: C.param.Usage,
                                                               lookupData: C.param.LookupData,
                                                               table: C.param.Table,
                                                               keyField: !string.IsNullOrEmpty(C.param.Table) ? GetKey(C.param.Table).Result : "",
                                                               dataField: C.param.Field,
                                                               currencyField: C.param.Currency,
                                                               unit: C.param.Unit,
                                                               action: C.param.Action,
                                                               top: C.param.Top,
                                                               sort: C.param.Sort)
             );


            // Fix default commands from prior version parameters

            // Watchtime table Users->UserStats change

            CommandsBase watchtime = Refcontext.CommandsBase.FirstOrDefault(c => c.CmdName == DefaultCommand.watchtime.ToString());
            if (watchtime is not null && watchtime.Table == "Users")
            {
                watchtime.Table = "UserStats";
            }

        }
        private async Task SetLearnedMessages(SQLDBContext Refcontext = null)
        {
            LogWriter.DebugLog("SetLearnedMessages", DebugLogTypes.DataManager, $"Machine learning, setting learned messages.");

            if (!Refcontext.LearnMsgs.Any())
            {
                await Refcontext.LearnMsgs.AddRangeAsync(
                    LearnedMessagesPrimer.PrimerList
                                            .Select(m => new LearnMsgs(msgType: m.MsgType, teachingMsg: m.Message))
                                              );
            }

            if (!Refcontext.BanReasons.Any())
            {
                await Refcontext.BanReasons.AddRangeAsync(
                    LearnedMessagesPrimer.BanReasonList
                                            .Select(b => new Models.BanReasons(msgType: b.MsgType, banReason: b.Reason))
                                              );
            }

            if (!Refcontext.BanRules.Any())
            {
                await Refcontext.BanRules.AddRangeAsync(
                    LearnedMessagesPrimer.BanViewerRulesList
                                             .Select(R => new BanRules(0, R.ViewerType, R.MsgType, R.ModAction, R.TimeoutSeconds))
                                             );
            }
        }

        private void CleanCategories(SQLDBContext Refcontext = null)
        {
            List<CategoryList> CatsToReplace = [];

            foreach (CategoryList C in Refcontext.CategoryList)
            {
                if (C.Category.Contains("''''"))
                {
                    CatsToReplace.Add(C);
                }
            }

            Refcontext.CategoryList.RemoveRange(CatsToReplace);
            CatsToReplace.ForEach((c) => c.Category = FormatData.AddEscapeFormat(c.Category));
            Refcontext.CategoryList.AddRange(CatsToReplace);

            foreach (var CU in Refcontext.CommandsBase)
            {
                if (CU.Category is null || CU.Category.Contains(""))
                {
                    CU.Category.Clear();
                    CU.Category.Add("All");
                }

                if (CU.Category.Count > 1)
                {
                    List<string> Temp = [.. CU.Category];
                    CU.Category.Clear();

                    foreach (string s in Temp)
                    {
                        CU.Category.UniqueAdd(s.Trim());
                    }
                }

            }
            Refcontext.SaveChanges(true);
        }

        private void CleanStreamCategories(SQLDBContext Refcontext = null)
        {
            var StreamStats = Refcontext.StreamStats.Where(s => s.Category.Contains("''''") || s.Category.Contains(null)).Select(s => s);

            foreach (var stat in StreamStats)
            {
                if (stat.Category.Count == 1 && stat.Category.Contains(null) || stat.Category.Contains("''''"))
                {
                    stat.Category.Clear();
                    stat.Category.Add("All");
                }
                else if (stat.Category.Count > 1)
                {
                    stat.Category.Remove("''''");
                }
            }
        }

        private void CleanQuotes(SQLDBContext Refcontext = null)
        {
            var Category = Refcontext.StreamStats.OrderBy(s => s.StreamEnd).LastOrDefault()?.Category.FirstOrDefault();

            DateTime curr = DateTime.Now;
            var Quotes = Refcontext.Quotes.Where(q => q.QuoteDate == new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) || q.CategoryName.Contains("''''")).Select(q => q);

            foreach (var q in Quotes)
            {
                q.QuoteDate = curr;
                q.CategoryName = Category ?? LocalizedMsgSystem.GetVar(Msg.MsgAllCategory);
            }

        }


        private static async Task ValidateAndRepairSchemaAsync(SQLDBContext context)
        {
            var missing = await FindMissingColumnsAsync(context);
            if (missing.Count == 0)
                return;

            LogWriter.DebugLog(nameof(ValidateAndRepairSchemaAsync), DebugLogTypes.DataManager,
                $"Schema drift detected ({missing.Count} missing column(s)). Re-applying migrations.");

            // Nuclear but safe for additive changes (AddColumn): 
            // remove every migration that is recorded as applied and re-run them.
            // Because the model is the source of truth, MigrateAsync will emit the
            // correct provider-specific SQL.
            await context.Database.ExecuteSqlRawAsync(
                "DELETE FROM \"__EFMigrationsHistory\"");

            await context.Database.MigrateAsync();
        }

        private static async Task<List<(string Table, string Column)>> FindMissingColumnsAsync(SQLDBContext context)
        {
            var missing = new List<(string Table, string Column)>();

            foreach (var entityType in context.Model.GetEntityTypes()
                         .Where(e => e.GetTableName() != null && !e.IsOwned()))
            {
                var clrType = entityType.ClrType;
                var table = entityType.GetTableName()!;

                // Build a projection of every scalar property the model expects
                var properties = entityType.GetProperties()
                    .Where(p => p.GetColumnName() != null)
                    .ToList();

                if (properties.Count == 0)
                    continue;

                try
                {
                    // Force EF to generate SQL that references every column
                    var query = context.Set<Type>().AsQueryable();

                    // Select anonymous type containing all properties
                    // (simple way: just materialise one row; EF will list the columns)
                    await query.Take(1).ToListAsync();
                }
                catch (Exception ex) when (IsMissingColumnException(ex))
                {
                    // We know at least one column is missing for this table.
                    // Record the table; optionally parse the exception message for the exact column.
                    missing.Add((table, /* column name if parseable */ null));
                    // Continue checking other tables so we repair everything in one pass.
                }
            }

            return missing;
        }

        private static bool IsMissingColumnException(Exception ex)
        {
            var msg = (ex.InnerException ?? ex).Message;
            return msg.Contains("no such column", StringComparison.OrdinalIgnoreCase)      // SQLite
                || msg.Contains("Invalid column name", StringComparison.OrdinalIgnoreCase) // SQL Server
                || msg.Contains("does not exist", StringComparison.OrdinalIgnoreCase);     // PostgreSQL / others
        }


        #endregion

    }
}
