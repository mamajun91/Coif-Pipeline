using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using coif.Dtos;
using coif.Entities;
using coif.FluentPipeline.Core;
using coif.FluentPipeline.Domain;
using coif.FluentPipeline.Advanced;
using coif.FluentPipeline.Experimental;

namespace coif.Service
{
    public class ServiceCoiffeurs : IServiceCoiffeurs
    {
        private readonly List<Coiffeur> _coiffeurs;
        private readonly IMapper _mapper;

        public ServiceCoiffeurs(IMapper mapper)
        {
            _mapper = mapper;

            _coiffeurs = new List<Coiffeur>
            {
                new() { Id = 1, Name = "Alice", Specialty = "Coloring", ContactNumber = "123-456-7890" },
                new() { Id = 2, Name = "Bob",   Specialty = "Cutting",  ContactNumber = "987-654-3210" }
            };
        }

        // 1. Obtenir tous les coiffeurs
        public async Task<List<CoiffeurDto>> GetAllCoiffeursAsync()
        {
            try
            {
                return await PipelineSmartBuilder<List<Coiffeur>>
                    .Start(() => Task.FromResult(PipeAsync.From(_coiffeurs)))
                    .Validate(list => list.Any(), "Aucun coiffeur trouvé")
                    .Step(list => _mapper.Map<List<CoiffeurDto>>(list))
                    .Tap(log: list => Console.WriteLine($" {list.Count} coiffeurs chargés"))
                    .RunAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
                return new List<CoiffeurDto>();
            }
        }

        // 2. Obtenir un coiffeur par ID
        public async Task<CoiffeurDto?> GetCoiffeurByIdAsync(int id)
        {
            try
            {
                return await PipelineSmartBuilder<Coiffeur?>
                    .Start(() => Task.FromResult(PipeAsync.From(_coiffeurs.Find(c => c.Id == id))))
                    .Validate(c => c != null, $"Aucun coiffeur trouvé pour l'id {id}")
                    .Step(c => _mapper.Map<CoiffeurDto>(c!))
                    .Tap(log: c => Console.WriteLine($" Coiffeur {c.Name} trouvé"))
                    .Catch(_ => new CoiffeurDto { Name = "Erreur", Specialty = "", ContactNumber = "" })
                    .RunAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
                return new CoiffeurDto { Name = "Erreur", Specialty = "", ContactNumber = "" };
            }
        }

        // 3. Créer un coiffeur
        public async Task<CoiffeurDto> CreateCoiffeurAsync(CreateCoiffeurDto newCoiffeur)
        {
            try
            {
                return await PipelineSmartBuilder<CreateCoiffeurDto>
                    .Start(() => Task.FromResult(PipeAsync.From(newCoiffeur)))
                    .Validate(dto => !string.IsNullOrWhiteSpace(dto.Name), "Le nom est obligatoire")
                    .Step(dto => _mapper.Map<Coiffeur>(dto))
                    .Tap(log: c => c.Id = _coiffeurs.Count + 1)
                    .Tap(save: async () => await Task.Run(() => _coiffeurs.Add(_coiffeurs.Last())))
                    .Step(c => _mapper.Map<CoiffeurDto>(c))
                    .Tap(log: dto => Console.WriteLine($" Nouveau coiffeur créé : {dto.Name}"))
                    .Catch(_ => new CoiffeurDto { Name = "Erreur", Specialty = "", ContactNumber = "" })
                    .RunAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur création : {ex.Message}");
                return new CoiffeurDto { Name = "Erreur", Specialty = "", ContactNumber = "" };
            }
        }

        // 4. Mettre à jour un coiffeur
        public async Task<CoiffeurDto> UpdateCoiffeurAsync(int id, UpdatedCoiffeurDto dto)
        {
            try
            {
                return await PipelineSmartBuilder<Coiffeur?>
                    .Start(() => Task.FromResult(PipeAsync.From(_coiffeurs.Find(c => c.Id == id))))
                    .Validate(c => c != null, $"Aucun coiffeur trouvé pour l'id {id}")
                    .Step(c => _mapper.Map(dto, c!))
                    .Tap(save: async () =>
                    {
                        var index = _coiffeurs.FindIndex(x => x.Id == id);
                        if (index >= 0)
                            await Task.Run(() => _coiffeurs[index] = _coiffeurs.Find(x => x.Id == id)!);
                    })
                    .Step(c => _mapper.Map<CoiffeurDto>(c))
                    .Tap(log: d => Console.WriteLine($" Coiffeur mis à jour : {d.Name}"))
                    .Catch(_ => new CoiffeurDto { Name = "Erreur", Specialty = "", ContactNumber = "" })
                    .RunAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur mise à jour : {ex.Message}");
                return new CoiffeurDto { Name = "Erreur", Specialty = "", ContactNumber = "" };
            }
        }

        // 5. Supprimer un coiffeur
        public async Task DeleteCoiffeurAsync(int id)
        {
            try
            {
                await PipelineSmartBuilder<Coiffeur?>
                    .Start(() => Task.FromResult(PipeAsync.From(_coiffeurs.Find(c => c.Id == id))))
                    .Validate(c => c != null, $"Aucun coiffeur trouvé pour l'id {id}")
                    .Tap(save: async () => await Task.Run(() =>
                    {
                        var entity = _coiffeurs.Find(c => c.Id == id);
                        if (entity != null) _coiffeurs.Remove(entity);
                    }),
                    log: c => Console.WriteLine($" Coiffeur supprimé : {c.Name}"))
                    .Catch(ex =>
                    {
                        Console.WriteLine($"Erreur suppression : {ex.Message}");
                        return null!;
                    })
                    .RunAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur suppression : {ex.Message}");
            }
        }
    }
}



        

